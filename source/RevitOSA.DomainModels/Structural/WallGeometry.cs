using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Геометрия стены. Повторяет OLD GeometryWallCache.
///     Лист: зависит только от Revit API.
/// </summary>
public class WallGeometry : GeometryBase
{
    /// <summary>
    ///     Стена Revit.
    /// </summary>
    public Wall Wall { get; }

    /// <summary>
    ///     Id базового уровня стены.
    /// </summary>
    public ElementId BaseLevelId => LvlIds.Bot;

    /// <summary>
    ///     Id верхнего уровня стены.
    /// </summary>
    public ElementId TopLevelId => LvlIds.Top;

    /// <summary>
    ///     Конструктор геометрии стены.
    /// </summary>
    /// <param name="wall">Стена Revit.</param>
    /// <exception cref="ArgumentNullException">Если wall равен null.</exception>
    /// <exception cref="ArgumentException">Если элемент не имеет LocationCurve.</exception>
    public WallGeometry(Wall wall) : base(wall)
    {
        Wall = wall;

        if (wall.Location is not LocationCurve locationCurve)
            throw new ArgumentException("Элемент не имеет LocationCurve", nameof(wall));

        LvlIds = new LevelIds
        {
            Bot = wall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT)?.AsElementId() ?? ElementId.InvalidElementId,
            Top = wall.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE)?.AsElementId() ?? ElementId.InvalidElementId,
            Base = wall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT)?.AsElementId() ?? ElementId.InvalidElementId
        };

        double height = wall.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0;
        double baseOffset = wall.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.AsDouble() ?? 0;
        double topOffset = wall.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.AsDouble() ?? 0;

        Curve curve = locationCurve.Curve;
        XYZ xDir = curve is Line line ? line.Direction : curve.ComputeDerivatives(0.5, true).BasisX.Normalize();

        Level? baseLevel = Doc.GetElement(LvlIds.Bot) as Level;
        double baseElevation = baseLevel?.Elevation ?? 0;
        double basePointZ = BasePoint?.Position.Z ?? 0;

        Dirs = new Directions { X = xDir, Y = wall.Orientation, Z = XYZ.BasisZ };

        Dims = new ControlDimensions
        {
            L = curve.Length,
            T = wall.Width,
            H = height,
            OffsetBot = baseOffset,
            OffsetTop = topOffset,
            ZBot = baseElevation + baseOffset,
            ZTop = baseElevation + baseOffset + height
        };

        // Трансформация кривой через BasePoint.Position (как в OLD)
        Curve transformedCurve = curve.CreateTransformed(
            Transform.CreateTranslation(Dirs.Z * (Dims.OffsetBot - basePointZ)));

        Origins = new ControlPoints
        {
            CenterStartBottom = transformedCurve.GetEndPoint(0),
            CenterMiddleBottom = transformedCurve.Evaluate(0.5, true),
            CenterEndBottom = transformedCurve.GetEndPoint(1),
            CenterMiddleMiddle = transformedCurve.Evaluate(0.5, true) + Dirs.Z * height / 2,
            CenterStartTop = transformedCurve.GetEndPoint(0) + Dirs.Z * height,
            CenterMiddleTop = transformedCurve.Evaluate(0.5, true) + Dirs.Z * height,
            CenterEndTop = transformedCurve.GetEndPoint(1) + Dirs.Z * height
        };

        Lines = new ControlLines
        {
            CenterBot = Line.CreateBound(Origins.CenterStartBottom, Origins.CenterEndBottom),
            CenterTop = Line.CreateBound(Origins.CenterStartTop, Origins.CenterEndTop)
        };

        BoundingBoxXYZ? bbox = wall.get_BoundingBox(null);
        if (bbox != null) Outline = new Outline(bbox.Min, bbox.Max);
    }

    /// <summary>
    ///     Вычисляет Solid и группирует грани по сторонам.
    /// </summary>
    public override void GetSolidData()
    {
        base.GetSolidData();
        GetExtendedFacesData();
    }

    /// <summary>
    ///     Вычисляет Solid в целевом документе и группирует грани по сторонам.
    /// </summary>
    /// <param name="targetDoc">Целевой документ.</param>
    public override void GetSolidData(Document targetDoc)
    {
        base.GetSolidData(targetDoc);
        GetExtendedFacesData();
    }
}
