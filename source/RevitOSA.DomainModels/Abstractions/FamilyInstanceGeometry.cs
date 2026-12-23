using RevitOSA.Common.Extensions;
using RevitOSA.Common.Tools;

namespace RevitOSA.DomainModels.Abstractions;

/// <summary>
///     Базовая геометрия экземпляра семейства (колонна/балка/отверстие/ЗД).
///     Воспроизводит OLD GeometryFamilyInstanceCache: направления, размеры (H/B), контрольные точки.
///     Лист: зависит только от Revit API и Common.
/// </summary>
public abstract class FamilyInstanceGeometry : GeometryBase
{
    /// <summary>
    ///     Экземпляр семейства.
    /// </summary>
    public FamilyInstance Instance { get; }

    /// <summary>
    ///     Конструктор геометрии экземпляра семейства.
    /// </summary>
    /// <param name="inst">Экземпляр семейства.</param>
    /// <exception cref="System.ArgumentNullException">Если inst равен null.</exception>
    protected FamilyInstanceGeometry(FamilyInstance inst) : base(inst)
    {
        Instance = inst;

        XYZ xDir = inst.GetTransform().BasisX;
        XYZ yDir = inst.GetTransform().BasisY;
        XYZ location = inst.Location is LocationPoint lp
            ? lp.Point - BasePointPosition
            : inst.GetTransform().Origin - BasePointPosition;
        double sill = inst.get_Parameter(BuiltInParameter.INSTANCE_SILL_HEIGHT_PARAM)?.AsDouble() ?? 0;

        Dirs = new Directions { X = xDir, Y = yDir, Z = xDir.CrossProduct(yDir) };

        Parameter? parH = inst.GetHeightParameter();
        Parameter? parB = inst.GetWidthParameter();
        double h;
        double b;
        if (parH is { HasValue: true } && parB is { HasValue: true })
        {
            h = parH.AsDouble();
            b = parB.AsDouble();
        }
        else
        {
            BoundingBoxXYZ bbox = inst.get_BoundingBox(null);
            h = bbox.Max.Z - bbox.Min.Z;
            b = bbox.Max.Y - bbox.Min.Y;
        }

        Dims = new ControlDimensions
        {
            H = h,
            B = b,
            ZBot = location.Z,
            ZTop = location.Z + h,
            OffsetBot = sill,
            OffsetTop = sill + h
        };

        Origins = new ControlPoints
        {
            CenterStartBottom = location - Dirs.X * b / 2,
            CenterMiddleBottom = location,
            CenterEndBottom = location + Dirs.X * b / 2,
            CenterMiddleMiddle = location + Dirs.Z * h / 2,
            CenterStartTop = location - Dirs.X * b / 2 + Dirs.Z * h,
            CenterMiddleTop = location + Dirs.Z * h,
            CenterEndTop = location + Dirs.X * b / 2 + Dirs.Z * h
        };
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
