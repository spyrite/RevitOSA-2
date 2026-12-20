using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Геометрия плиты Revit.
///     Воспроизводит OLD GeometrySlabCache.
///     Лист: зависит только от Revit API.
/// </summary>
public class SlabGeometry : GeometryBase
{
    /// <summary>
    ///     Плита Revit.
    /// </summary>
    public Floor Slab { get; }

    /// <summary>
    ///     Id уровня плиты.
    /// </summary>
    public ElementId LevelId => LvlIds.Base;

    /// <summary>
    ///     Конструктор геометрии плиты.
    /// </summary>
    /// <param name="slab">Плита Revit.</param>
    /// <exception cref="System.ArgumentNullException">Если slab равен null.</exception>
    public SlabGeometry(Floor slab) : base(slab)
    {
        Slab = slab;

        Transform transform = Transform.CreateRotation(XYZ.BasisZ, slab.SpanDirectionAngle);

        Dirs = new Directions
        {
            X = transform.OfVector(XYZ.BasisX),
            Y = transform.OfVector(XYZ.BasisY),
            Z = slab.GetNormalAtVerticalProjectionPoint(new XYZ(), FloorFace.Top)
        };

        double thickness = slab.get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM)?.AsDouble() ?? 0;
        double zBot = slab.GetVerticalProjectionPoint(new XYZ(), FloorFace.Bottom).Z;
        double zTop = slab.GetVerticalProjectionPoint(new XYZ(), FloorFace.Top).Z;

        Dims = new ControlDimensions
        {
            T = thickness,
            ZBot = zBot,
            ZTop = zTop
        };

        LvlIds = new LevelIds
        {
            Base = slab.LevelId
        };

        BoundingBoxXYZ? bbox = slab.get_BoundingBox(null);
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
