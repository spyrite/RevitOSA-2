using RevitOSA.Common.Extensions;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Architectural;

/// <summary>
///     Модель перегородки Revit.
///     Перегородка — это Wall с Kind != Structural, армируется, но относится к архитектурным элементам.
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class PartitionModel(Element elem) : RebarHostModel(elem)
{
    private PartitionGeometry? _geometry;

    /// <summary>
    ///     Перегородка Revit.
    /// </summary>
    public Wall Partition { get; } = elem is Wall w
        ? w
        : throw new System.ArgumentException("Элемент не является перегородкой", nameof(elem));

    /// <summary>
    ///     Геометрия перегородки.
    /// </summary>
    public override PartitionGeometry Geometry => _geometry ??= new PartitionGeometry(Partition);

    /// <summary>
    ///     Высота перегородки.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Толщина перегородки.
    /// </summary>
    public double Thickness => Geometry.Dims.T;

    /// <summary>
    ///     Длина перегородки.
    /// </summary>
    public double Length => Geometry.Dims.L;

    /// <summary>
    ///     Смещение от базового уровня.
    /// </summary>
    public double BaseOffset => Geometry.Dims.OffsetBot;

    /// <summary>
    ///     Смещение от верхнего уровня.
    /// </summary>
    public double TopOffset => Geometry.Dims.OffsetTop;

    /// <summary>
    ///     Отметка нижней грани.
    /// </summary>
    public double ZBot => Geometry.Dims.ZBot;

    /// <summary>
    ///     Отметка верхней грани.
    /// </summary>
    public double ZTop => Geometry.Dims.ZTop;

    /// <summary>
    ///     Id базового уровня.
    /// </summary>
    public ElementId BaseLevelId => Geometry.LvlIds.Bot;

    /// <summary>
    ///     Id верхнего уровня.
    /// </summary>
    public ElementId TopLevelId => Geometry.LvlIds.Top;

    /// <summary>
    ///     Базовый уровень перегородки.
    /// </summary>
    public Level? BaseLevel => Doc.GetElement(BaseLevelId) as Level;

    /// <summary>
    ///     Верхний уровень перегородки.
    /// </summary>
    public Level? TopLevel => Doc.GetElement(TopLevelId) as Level;

    /// <summary>
    ///     Тип перегородки.
    /// </summary>
    public WallType WallType => Partition.WallType;

    /// <summary>
    ///     Название типа перегородки.
    /// </summary>
    public string? TypeName => WallType.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM)?.AsString();

    /// <summary>
    ///     Марка перегородки.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);

    /// <summary>
    ///     Зона (общий параметр p_Identity_Zone).
    /// </summary>
    public new string? Zone => Partition.get_Parameter(ParameterGuids.p_Identity_Zone)?.AsString();

    /// <summary>
    ///     Блок/секция (общий параметр p_Identity_Section).
    /// </summary>
    public new string? Section => Partition.get_Parameter(ParameterGuids.p_Identity_Section)?.AsString();

    /// <summary>
    ///     Класс бетона из материала первого слоя конструкции (переопределяет параметр элемента).
    /// </summary>
    public new string? BClass
    {
        get
        {
            List<CompoundStructureLayer> layers = WallType.GetCompoundStructure()?.GetLayers().ToList() ?? [];
            if (layers.Count == 0) return base.BClass;
            if (Doc.GetElement(layers[0].MaterialId) is not Material material) return base.BClass;
            if (!material.IsParameterExistAndHasValue(ParameterNames.pp_BClass)) return base.BClass;
            Parameter par = material.GetParameters(ParameterNames.pp_BClass)[0];
            return par.StorageType switch
            {
                StorageType.Integer => "B" + par.AsInteger(),
                StorageType.Double => "B" + par.AsDouble(),
                StorageType.String => par.AsString(),
                _ => base.BClass
            };
        }
    }

    /// <summary>
    ///     Id отверстий/проёмов, вставленных в перегородку (сырые ElementId).
    /// </summary>
    /// <returns>Список Id FamilyInstance-вставок, хостом которых является эта перегородка.</returns>
    public List<ElementId> GetVoidIds()
        => [.. Partition.FindInserts(false, false, false, false)
            .Where(id => Doc.GetElement(id) is FamilyInstance fi && fi.Host?.Id == Partition.Id)];
}
