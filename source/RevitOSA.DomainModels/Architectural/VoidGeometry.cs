using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Architectural;

/// <summary>
///     Геометрия отверстия (дверь/окно/проём).
///     Воспроизводит OLD GeometryVoidCache.
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class VoidGeometry : FamilyInstanceGeometry
{
    /// <summary>
    ///     Геометрия хоста отверстия (для GetWallVoidSolid).
    /// </summary>
    public GeometryBase? HostGeom { get; }

    /// <summary>
    ///     Контурные линии отверстия.
    /// </summary>
    public List<Line>? SketchLines { get; private set; }

    /// <summary>
    ///     Конструктор геометрии отверстия без хоста.
    /// </summary>
    /// <param name="voidElem">Отверстие Revit (FamilyInstance).</param>
    /// <exception cref="System.ArgumentNullException">Если voidElem равен null.</exception>
    public VoidGeometry(FamilyInstance voidElem) : base(voidElem)
    {
    }

    /// <summary>
    ///     Конструктор геометрии отверстия с хостом.
    /// </summary>
    /// <param name="voidElem">Отверстие Revit (FamilyInstance).</param>
    /// <param name="hostGeom">Геометрия хоста.</param>
    /// <exception cref="System.ArgumentNullException">Если voidElem или hostGeom равны null.</exception>
    public VoidGeometry(FamilyInstance voidElem, GeometryBase hostGeom) : base(voidElem)
    {
        HostGeom = hostGeom;
        GetSketchLines();
    }

    /// <summary>
    ///     Возвращает грани отверстия, не касающиеся хоста (свободные).
    /// </summary>
    /// <param name="wallGeom">Геометрия стены-хоста.</param>
    /// <returns>Список свободных граней.</returns>
    public List<PlanarFace> GetAttachedFaces(GeometryBase wallGeom)
    {
        if (wallGeom.Solid == null) wallGeom.GetSolidData();
        if (Solid == null) GetWallVoidSolid(wallGeom);
        if (Solid == null || Faces?.FrontContour == null) return [];

        List<PlanarFace> attachedFaces = [];
        foreach (PlanarFace face in Faces.FrontContour)
        {
            XYZ center = face.Evaluate(new UV(10 / 304.8, 10 / 304.8));
            Line cutLine = Line.CreateBound(center, center + face.FaceNormal.Normalize() * 10 / 304.8);
            List<Curve> spotLines = wallGeom.Solid != null ? [.. wallGeom.Solid.IntersectWithCurve(cutLine, null)] : [];
            if (spotLines.Count == 0) attachedFaces.Add(face);
        }
        return attachedFaces;
    }

    /// <summary>
    ///     Возвращает грани отверстия, касающиеся хоста (примыкающие).
    /// </summary>
    /// <param name="wallGeom">Геометрия стены-хоста.</param>
    /// <returns>Список примыкающих граней.</returns>
    public List<PlanarFace> GetBoundFaces(GeometryBase wallGeom)
    {
        if (wallGeom.Solid == null) wallGeom.GetSolidData();
        if (Solid == null) GetWallVoidSolid(wallGeom);
        if (Solid == null || Faces?.FrontContour == null || wallGeom.Faces?.FrontContour == null) return [];

        List<PlanarFace> boundFaces = [];
        foreach (PlanarFace voidFace in Faces.FrontContour)
        {
            XYZ center = voidFace.Evaluate(new UV(10 / 304.8, 10 / 304.8));
            foreach (PlanarFace hostFace in wallGeom.Faces.FrontContour)
            {
                IntersectionResult project = hostFace.Project(center);
                if (project != null && Math.Round(project.Distance * 304.8) == 0)
                {
                    boundFaces.Add(hostFace);
                    break;
                }
            }
        }
        return boundFaces;
    }

    /// <summary>
    ///     Возвращает смещение низа отверстия от низа хоста.
    /// </summary>
    /// <returns>Смещение в футах (0, если хост не задан).</returns>
    public double GetOffsetFromWallBottom()
    {
        double offset = 0;
        if (HostGeom != null) offset = Dims.ZBot - HostGeom.Dims.ZBot;
        return offset;
    }

    /// <summary>
    ///     Строит твёрдое тело отверстия на основе невидимых линий хоста-стены.
    /// </summary>
    /// <param name="wallGeom">Геометрия стены-хоста.</param>
    public void GetWallVoidSolid(GeometryBase wallGeom)
    {
        Options opt = new()
        {
            IncludeNonVisibleObjects = true
        };
        List<GeometryObject> geometry = [.. Instance.get_Geometry(opt)];
        GeometryInstance? gi = geometry.FirstOrDefault(g => g is GeometryInstance) as GeometryInstance;
        List<GeometryObject> geomInst = gi?.GetInstanceGeometry().ToList() ?? [];
        List<Line> lines = [.. geomInst.OfType<Line>()];

        List<Line> contourLines = [];
        if (wallGeom.Solid == null) wallGeom.GetSolidData();
        if (wallGeom.Solid == null || wallGeom.UnboundFaces?.SideLong == null || wallGeom.UnboundFaces.SideLong.Count == 0) return;

        Plane plane = wallGeom.UnboundFaces.SideLong.First();
        foreach (Line line in lines)
        {
            plane.Project(line.Evaluate(0.5, true), out UV uv, out double dst);
            if (Math.Round(dst * 304.8) == 0) contourLines.Add(line);
        }

        List<XYZ>? contourPoints = GeometryTools.GetOrderedVerticesFromLineSet(contourLines);
        if (contourPoints == null || contourPoints.Count < 3) return;

        CurveLoop cl = new();
        for (int i = 0; i < contourPoints.Count - 1; i++)
            cl.Append(Line.CreateBound(contourPoints[i], contourPoints[i + 1]));
        cl.Append(Line.CreateBound(contourPoints.Last(), contourPoints.First()));

        Solid = GeometryCreationUtilities.CreateExtrusionGeometry([cl], -plane.Normal, wallGeom.Dims.T);
        GetPrimaryFacesData();
        GetExtendedFacesData();
    }

    /// <summary>
    ///     Строит контурные линии отверстия по геометрии хоста.
    /// </summary>
    private void GetSketchLines()
    {
        if (HostGeom == null || Origins?.CenterStartBottom == null || Origins.CenterEndBottom == null) return;
        if (HostGeom.Dirs.Y == null || HostGeom.Dirs.Z == null) return;

        XYZ p0 = Origins.CenterStartBottom + HostGeom.Dirs.Y * HostGeom.Dims.T / 2;
        XYZ p1 = p0 + HostGeom.Dirs.Z * Dims.H;
        XYZ p2 = Origins.CenterEndBottom + HostGeom.Dirs.Y * HostGeom.Dims.T / 2 + HostGeom.Dirs.Z * Dims.H;
        XYZ p3 = p2 - HostGeom.Dirs.Z * Dims.H;
        SketchLines =
        [
            Line.CreateBound(p0, p1),
            Line.CreateBound(p1, p2),
            Line.CreateBound(p2, p3),
            Line.CreateBound(p3, p0)
        ];
    }
}
