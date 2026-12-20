using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Components;

/// <summary>
///     Геометрия торца стены (для раскладки краевого армирования).
///     Solid строится выдавливанием прямоугольника в плане.
///     Лист: зависит только от Revit API.
/// </summary>
public class WallEndGeometry : GeometryBase
{
    /// <summary>
    ///     Родительская геометрия стены.
    /// </summary>
    public WallGeometry ParentGeometry { get; }

    /// <summary>
    ///     Начальная точка торца.
    /// </summary>
    public XYZ Origin { get; }

    /// <summary>
    ///     Направление оси X торца.
    /// </summary>
    public XYZ XDir { get; }

    /// <summary>
    ///     Длина торцевой зоны.
    /// </summary>
    public double EdgeLength { get; }

    /// <summary>
    ///     Конструктор геометрии торца стены.
    /// </summary>
    /// <param name="parentGeometry">Родительская геометрия стены.</param>
    /// <param name="origin">Начальная точка торца (совпадает с концом стены).</param>
    /// <param name="xDir">Направление оси X торца (от стены или к стене).</param>
    /// <param name="edgeLength">Длина торцевой зоны (из настроек армирования).</param>
    /// <exception cref="System.ArgumentNullException">Если parentGeometry или origin равны null.</exception>
    public WallEndGeometry(WallGeometry parentGeometry, XYZ origin, XYZ xDir, double edgeLength)
        : base(parentGeometry.Element)
    {
        ParentGeometry = parentGeometry;
        Origin = origin;
        XDir = xDir;
        EdgeLength = edgeLength;

        Dirs = new Directions
        {
            X = xDir,
            Y = parentGeometry.Dirs.Y,
            Z = parentGeometry.Dirs.Z
        };

        Dims = new ControlDimensions
        {
            L = edgeLength,
            T = parentGeometry.Dims.T,
            H = parentGeometry.Dims.H
        };

        Origins = new ControlPoints
        {
            CenterStartBottom = origin,
            CenterMiddleBottom = origin + Dirs.X * edgeLength / 2,
            CenterEndBottom = origin + Dirs.X * edgeLength
        };
    }

    /// <summary>
    ///     Вычисляет Solid торца выдавливанием прямоугольника в плане.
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
            points.Add(center + Dirs.X * Dims.T * tokens[0] + Dirs.Y * (Dims.T / 2) * tokens[1]);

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
    ///     Строит Outline торца.
    /// </summary>
    public void GetOutline()
    {
        if (Origins?.CenterMiddleBottom == null) return;
        XYZ center = Origins.CenterMiddleBottom;
        XYZ p0 = center - GeometryTools.VecABS(Dirs.X) * Dims.T - GeometryTools.VecABS(Dirs.Y) * Dims.T / 2;
        XYZ p1 = center + GeometryTools.VecABS(Dirs.X) * Dims.T + GeometryTools.VecABS(Dirs.Y) * Dims.T / 2 + Dirs.Z * Dims.H;
        Outline = new Outline(p0, p1);
    }
}
