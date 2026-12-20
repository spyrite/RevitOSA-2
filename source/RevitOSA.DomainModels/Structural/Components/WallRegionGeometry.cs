using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Components;

/// <summary>
///     Геометрия участка стены (между пересечениями/концами).
///     Содержит направления, размеры, контрольные точки и линии участка.
///     Лист: зависит только от Revit API.
/// </summary>
public class WallRegionGeometry : GeometryBase
{
    /// <summary>
    ///     Стена Revit, к которой принадлежит участок.
    /// </summary>
    public Wall Wall { get; }

    /// <summary>
    ///     Начальная точка участка.
    /// </summary>
    public XYZ StartPoint { get; }

    /// <summary>
    ///     Конечная точка участка.
    /// </summary>
    public XYZ EndPoint { get; }

    /// <summary>
    ///     Конструктор геометрии участка стены.
    /// </summary>
    /// <param name="wall">Стена Revit.</param>
    /// <param name="startPoint">Начальная точка участка.</param>
    /// <param name="endPoint">Конечная точка участка.</param>
    /// <exception cref="ArgumentNullException">Если wall, startPoint или endPoint равны null.</exception>
    public WallRegionGeometry(Wall wall, XYZ startPoint, XYZ endPoint) : base(wall)
    {
        Wall = wall ?? throw new ArgumentNullException(nameof(wall));
        StartPoint = startPoint ?? throw new ArgumentNullException(nameof(startPoint));
        EndPoint = endPoint ?? throw new ArgumentNullException(nameof(endPoint));

        if (wall.Location is not LocationCurve locationCurve)
            throw new ArgumentException("Элемент не имеет LocationCurve", nameof(wall));

        Curve curve = locationCurve.Curve;
        XYZ direction = curve is Line line ? line.Direction : XYZ.BasisX;

        Dirs = new Directions
        {
            X = direction,
            Y = wall.Orientation,
            Z = XYZ.BasisZ
        };

        Line regionLine = Line.CreateBound(startPoint, endPoint);
        double length = regionLine.Length;
        double height = wall.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0;
        double baseOffset = wall.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.AsDouble() ?? 0;

        Dims = new ControlDimensions
        {
            L = length,
            T = wall.Width,
            H = height,
            OffsetBot = baseOffset,
            ZBot = startPoint.Z,
            ZTop = startPoint.Z + height
        };

        Origins = new ControlPoints
        {
            CenterStartBottom = startPoint,
            CenterMiddleBottom = regionLine.Evaluate(0.5, true),
            CenterEndBottom = endPoint,
            CenterMiddleMiddle = regionLine.Evaluate(0.5, true) + Dirs.Z * height / 2,
            CenterStartTop = startPoint + Dirs.Z * height,
            CenterMiddleTop = regionLine.Evaluate(0.5, true) + Dirs.Z * height,
            CenterEndTop = endPoint + Dirs.Z * height
        };

        Lines = new ControlLines
        {
            CenterBot = regionLine,
            CenterTop = Line.CreateBound(Origins.CenterStartTop, Origins.CenterEndTop)
        };
    }
}
