using RevitOSA.Common.Extensions;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Модель стены Revit.
///     Содержит параметры стены, геометрию, слои и связанные отверстия (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class WallModel(Element elem) : RebarHostModel(elem)
{
    /// <summary>
    ///     Геометрия стены (ленивое вычисление).
    /// </summary>
    private WallGeometry? _geometry;

    /// <summary>
    ///     Слои конструкции стены (ленивое вычисление).
    /// </summary>
    private List<CompoundStructureLayer>? _layers;

    /// <summary>
    ///     Стена Revit.
    /// </summary>
    public Wall Wall { get; } = elem is Wall w
        ? w
        : throw new System.ArgumentException("Элемент не является стеной", nameof(elem));

    /// <summary>
    ///     Геометрия стены.
    /// </summary>
    public override WallGeometry Geometry => _geometry ??= new WallGeometry(Wall);

    /// <summary>
    ///     Слои конструкции стены (CompoundStructure). Пустой список, если состав не определён.
    /// </summary>
    public List<CompoundStructureLayer> Layers =>
        _layers ??= Wall.WallType.GetCompoundStructure()?.GetLayers().ToList() ?? [];

    /// <summary>
    ///     Высота стены.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Толщина стены.
    /// </summary>
    public double Thickness => Geometry.Dims.T;

    /// <summary>
    ///     Длина стены.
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
    ///     Базовый уровень стены.
    /// </summary>
    public Level? BaseLevel => Doc.GetElement(BaseLevelId) as Level;

    /// <summary>
    ///     Верхний уровень стены.
    /// </summary>
    public Level? TopLevel => Doc.GetElement(TopLevelId) as Level;

    /// <summary>
    ///     Тип стены.
    /// </summary>
    public WallType WallType => Wall.WallType;

    /// <summary>
    ///     Название типа стены.
    /// </summary>
    public string? WallTypeName => WallType.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM)?.AsString();

    /// <summary>
    ///     Класс бетона из материала первого слоя конструкции (переопределяет параметр элемента).
    /// </summary>
    public new string? BClass
    {
        get
        {
            if (Layers.Count == 0) return base.BClass;
            if (Doc.GetElement(Layers[0].MaterialId) is not Material material) return base.BClass;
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
    ///     Id отверстий/проёмов, вставленных в стену (сырые ElementId; типизированные VoidModel — следующий кластер).
    /// </summary>
    /// <returns>Список Id FamilyInstance-вставок, хостом которых является эта стена.</returns>
    public List<ElementId> GetVoidIds()
        => [.. Wall.FindInserts(false, false, false, false)
            .Where(id => Doc.GetElement(id) is FamilyInstance fi && fi.Host?.Id == Wall.Id)];
}
