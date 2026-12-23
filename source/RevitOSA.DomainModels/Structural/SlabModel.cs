using RevitOSA.Common.Extensions;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Модель плиты Revit.
///     Содержит параметры плиты, геометрию и связанные элементы (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class SlabModel(Element elem) : RebarHostModel(elem)
{
    private SlabGeometry? _geometry;

    /// <summary>
    ///     Плита Revit.
    /// </summary>
    public Floor Slab { get; } = elem is Floor f
        ? f
        : throw new System.ArgumentException("Элемент не является плитой", nameof(elem));

    /// <summary>
    ///     Геометрия плиты.
    /// </summary>
    public override SlabGeometry Geometry => _geometry ??= new SlabGeometry(Slab);

    /// <summary>
    ///     Толщина плиты.
    /// </summary>
    public double Thickness => Geometry.Dims.T;

    /// <summary>
    ///     Отметка нижней грани.
    /// </summary>
    public double ZBot => Geometry.Dims.ZBot;

    /// <summary>
    ///     Отметка верхней грани.
    /// </summary>
    public double ZTop => Geometry.Dims.ZTop;

    /// <summary>
    ///     Id уровня плиты.
    /// </summary>
    public ElementId LevelId => Geometry.LvlIds.Base;

    /// <summary>
    ///     Уровень плиты.
    /// </summary>
    public Level? Level => Doc.GetElement(LevelId) as Level;

    /// <summary>
    ///     Тип плиты.
    /// </summary>
    public FloorType FloorType => Slab.FloorType;

    /// <summary>
    ///     Название типа плиты.
    /// </summary>
    public string? TypeName => FloorType.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM)?.AsString();

    /// <summary>
    ///     Марка плиты.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);

    /// <summary>
    ///     Зона (общий параметр p_Identity_Zone).
    /// </summary>
    public new string? Zone => Slab.get_Parameter(ParameterGuids.p_Identity_Zone)?.AsString();

    /// <summary>
    ///     Блок/секция (общий параметр p_Identity_Section).
    /// </summary>
    public new string? Section => Slab.get_Parameter(ParameterGuids.p_Identity_Section)?.AsString();

    /// <summary>
    ///     Класс бетона (проектный параметр pp_BClass).
    /// </summary>
    public new string? BClass
    {
        get
        {
            if (!Slab.IsParameterExistAndHasValue(ParameterNames.pp_BClass)) return null;
            Parameter par = Slab.GetParameters(ParameterNames.pp_BClass)[0];
            return par.AsString();
        }
    }

    /// <summary>
    ///     Id отверстий/проёмов, вставленных в плиту (сырые ElementId).
    /// </summary>
    /// <returns>Список Id FamilyInstance-вставок, хостом которых является эта плита.</returns>
    public List<ElementId> GetVoidIds()
        => [.. Slab.FindInserts(false, false, false, false)
            .Where(id => Doc.GetElement(id) is FamilyInstance fi && fi.Host?.Id == Slab.Id)];
}
