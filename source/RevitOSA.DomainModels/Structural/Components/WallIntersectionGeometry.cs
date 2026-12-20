using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Components;

/// <summary>
///     Геометрия пересечения стены с другим хостом (стена/колонна).
///     Solid строится выдавливанием прямоугольника в плане на высоту родительской стены.
///     Лист: зависит только от Revit API.
/// </summary>
public class WallIntersectionGeometry : GeometryBase
{
    /// <summary>
    ///     Родительская геометрия стены.
    /// </summary>
    public WallGeometry ParentGeometry { get; }

    /// <summary>
    ///     Геометрии примыкающих хостов (для определения размеров пересечения).
    /// </summary>
    public List<GeometryBase> AttachedGeometries { get; }

    /// <summary>
    ///     Центральная точка пересечения в плане.
    /// </summary>
    public XYZ Origin { get; }

    /// <summary>
    ///     Конструктор геометрии пересечения.
    /// </summary>
    /// <param name="parentGeometry">Родительская геометрия стены.</param>
    /// <param name="attachedGeometries">Геометрии примыкающих хостов (может быть null).</param>
    /// <param name="origin">Центральная точка пересечения.</param>
    /// <exception cref="System.ArgumentNullException">Если parentGeometry или origin равны null.</exception>
    public WallIntersectionGeometry(WallGeometry parentGeometry, List<GeometryBase>? attachedGeometries, XYZ origin)
        : base(parentGeometry.Element)
    {
        ParentGeometry = parentGeometry;
        AttachedGeometries = attachedGeometries ?? [];
        Origin = origin;

        XYZ yDir = parentGeometry.Dirs.Y;
        double l = parentGeometry.Dims.T;

        if (AttachedGeometries.Count > 0)
        {
            GeometryBase first = AttachedGeometries[0];
            if (GeometryTools.VecABS(parentGeometry.Dirs.X).IsAlmostEqualTo(GeometryTools.VecABS(first.Dirs.X)))
            {
                yDir = first.Dirs.Y;
                l = first.Dims.L;
            }
            else
            {
                yDir = first.Dirs.Y;
                l = first.Dims.T;
            }
        }

        Dirs = new Directions
        {
            X = parentGeometry.Dirs.X,
            Y = yDir,
            Z = parentGeometry.Dirs.Z
        };

        Dims = new ControlDimensions
        {
            L = l,
            H = parentGeometry.Dims.H,
            T = parentGeometry.Dims.T
        };

        Origins = new ControlPoints
        {
            CenterStartBottom = origin - Dirs.X * l / 2,
            CenterMiddleBottom = origin,
            CenterEndBottom = origin + Dirs.X * l / 2
        };
    }

    /// <summary>
    ///     Вычисляет Solid пересечения выдавливанием прямоугольника в плане.
    /// </summary>
    public override void GetSolidData()
    {
        if (Origins?.CenterMiddleBottom == null) return;
        XYZ center = Origins.CenterMiddleBottom;

        List<List<int>> tokenSets =
        [
            [0, -1],
            [1, -1],
            [1, 1],
            [0, 1]
        ];
        List<XYZ> points = [];
        foreach (List<int> tokens in tokenSets)
            points.Add(center + Dirs.X * (Dims.L / 2) * tokens[0] + Dirs.Y * (Dims.T / 2) * tokens[1]);

        List<Curve> lines =
        [
            Line.CreateBound(points[0], points[1]),
            Line.CreateBound(points[1], points[2]),
            Line.CreateBound(points[2], points[3]),
            Line.CreateBound(points[3], points[0])
        ];
        Solid = GeometryCreationUtilities.CreateExtrusionGeometry([CurveLoop.Create(lines)], Dirs.Z, Dims.H);
        GetPrimaryFacesData();
        GetExtendedFacesData();
    }

    /// <summary>
    ///     Строит Outline пересечения.
    /// </summary>
    public void GetOutline()
    {
        if (Origins?.CenterMiddleBottom == null) return;
        XYZ center = Origins.CenterMiddleBottom;
        XYZ p0 = center - GeometryTools.VecABS(Dirs.X) * Dims.L / 2 - GeometryTools.VecABS(Dirs.Y) * Dims.T / 2;
        XYZ p1 = center + GeometryTools.VecABS(Dirs.X) * Dims.L / 2 + GeometryTools.VecABS(Dirs.Y) * Dims.T / 2 + Dirs.Z * Dims.H;
        Outline = new Outline(p0, p1);
    }
}
