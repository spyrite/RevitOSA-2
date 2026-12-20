using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Components;

/// <summary>
///     Геометрия участка стены (между пересечениями/концами/отверстиями).
///     Solid строится вырезанием из Solid родительской стены двумя полупространствами.
///     Лист: зависит только от Revit API.
/// </summary>
public class WallRegionGeometry : GeometryBase
{
    /// <summary>
    ///     Родительская геометрия стены.
    /// </summary>
    public WallGeometry ParentGeometry { get; }

    /// <summary>
    ///     Начальная точка участка.
    /// </summary>
    public XYZ StartPoint { get; }

    /// <summary>
    ///     Конечная точка участка.
    /// </summary>
    public XYZ EndPoint { get; }

    /// <summary>
    ///     Флаги совпадения концов участка с концами стены.
    /// </summary>
    public List<bool> EndPointsCoincidentWithWallEndPoints { get; private set; } = [false, false];

    /// <summary>
    ///     Конструктор геометрии участка стены.
    /// </summary>
    /// <param name="parentGeometry">Родительская геометрия стены.</param>
    /// <param name="startPoint">Начальная точка участка.</param>
    /// <param name="endPoint">Конечная точка участка.</param>
    /// <exception cref="System.ArgumentNullException">Если любой из аргументов равен null.</exception>
    public WallRegionGeometry(WallGeometry parentGeometry, XYZ startPoint, XYZ endPoint)
        : base(parentGeometry.Element)
    {
        ParentGeometry = parentGeometry;
        StartPoint = startPoint;
        EndPoint = endPoint;

        Line centerBot = Line.CreateBound(startPoint, endPoint);

        Dirs = new Directions
        {
            X = centerBot.Direction.Normalize(),
            Y = parentGeometry.Dirs.Y,
            Z = parentGeometry.Dirs.Z
        };

        Dims = new ControlDimensions
        {
            L = centerBot.Length,
            H = parentGeometry.Dims.H,
            T = parentGeometry.Dims.T,
            ZBot = startPoint.Z
        };

        Origins = new ControlPoints
        {
            CenterStartBottom = startPoint,
            CenterMiddleBottom = centerBot.Evaluate(0.5, true),
            CenterEndBottom = endPoint
        };

        Lines = new ControlLines { CenterBot = centerBot };

        CheckCoincidenceWithWallEnds();
    }

    /// <summary>
    ///     Вычисляет Solid участка вырезанием из Solid родительской стены двумя полупространствами.
    /// </summary>
    public override void GetSolidData()
    {
        if (ParentGeometry.Solid == null) ParentGeometry.GetSolidData();
        if (ParentGeometry.Solid == null) return;
        if (Origins?.CenterStartBottom == null || Origins.CenterEndBottom == null) return;

        UnboundFaces = new UnboundElemFaces
        {
            Left = [Plane.CreateByNormalAndOrigin(Dirs.X, Origins.CenterStartBottom)],
            Right = [Plane.CreateByNormalAndOrigin(-Dirs.X, Origins.CenterEndBottom)]
        };

        Solid = BooleanOperationsUtils.CutWithHalfSpace(ParentGeometry.Solid, UnboundFaces.Left[0]);
        BooleanOperationsUtils.CutWithHalfSpaceModifyingOriginalSolid(Solid, UnboundFaces.Right[0]);
        GetPrimaryFacesData();
        GetExtendedFacesData();
    }

    /// <summary>
    ///     Вычисляет Solid в целевом документе.
    /// </summary>
    /// <param name="targetDoc">Целевой документ.</param>
    public override void GetSolidData(Document targetDoc)
    {
        ParentGeometry.GetSolidData(targetDoc);
        GetSolidData();
    }

    /// <summary>
    ///     Уточняет высоту участка по пересечению Solid с вертикальными линиями.
    /// </summary>
    public void GetAccurateHeight()
    {
        if (Solid == null) GetSolidData();
        if (Solid == null || Lines?.CenterBot == null) return;

        Curve centerBot = Lines.CenterBot;
        List<double> hs = [];
        for (int i = 0; i < 10; i++)
        {
            XYZ midPoint = centerBot.Evaluate(i / 10.0, true);
            Line cutLine = Line.CreateBound(midPoint, midPoint + Dirs.Z * Dims.H);
            List<Curve> spotLines = [.. Solid.IntersectWithCurve(cutLine, null)];
            if (spotLines.Count == 1) hs.Add(spotLines[0].Length);
        }
        if (hs.Count > 0)
        {
            ControlDimensions dims = Dims;
            dims.H = hs.Max();
            Dims = dims;
        }
    }

    /// <summary>
    ///     Строит Outline участка.
    /// </summary>
    public void GetOutline()
    {
        if (Origins?.CenterMiddleBottom == null) return;
        XYZ center = Origins.CenterMiddleBottom;
        XYZ p0 = center - GeometryTools.VecABS(Dirs.X) * Dims.L / 2 - GeometryTools.VecABS(Dirs.Y) * Dims.T / 2;
        XYZ p1 = center + GeometryTools.VecABS(Dirs.X) * Dims.L / 2 + GeometryTools.VecABS(Dirs.Y) * Dims.T / 2 + Dirs.Z * Dims.H;
        Outline = new Outline(p0, p1);
    }

    /// <summary>
    ///     Проверяет совпадение концов участка с концами родительской стены.
    /// </summary>
    private void CheckCoincidenceWithWallEnds()
    {
        if (Origins?.CenterStartBottom == null || Origins.CenterEndBottom == null
            || ParentGeometry.Origins?.CenterStartBottom == null || ParentGeometry.Origins.CenterEndBottom == null)
            return;

        List<XYZ> checkPoints =
        [
            Origins.CenterStartBottom,
            Origins.CenterEndBottom,
            ParentGeometry.Origins.CenterStartBottom,
            ParentGeometry.Origins.CenterEndBottom
        ];
        for (int i = 0; i < 2; i++)
            if (checkPoints[i].IsAlmostEqualTo(checkPoints[i + 2]))
                EndPointsCoincidentWithWallEndPoints[i] = true;
    }
}
