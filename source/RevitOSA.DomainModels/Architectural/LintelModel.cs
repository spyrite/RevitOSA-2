using RevitOSA.Common.Extensions;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Architectural;

/// <summary>
///     Модель перемычки Revit (FamilyInstance).
///     Содержит параметры перемычки (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class LintelModel : ElementModelBase
{
    /// <summary>
    ///     Перемычка Revit (FamilyInstance).
    /// </summary>
    public FamilyInstance Lintel { get; }

    /// <summary>
    ///     Тип перемычки (FamilySymbol).
    /// </summary>
    public FamilySymbol ElemType { get; }

    /// <summary>
    ///     Марка перемычки.
    /// </summary>
    public string? Mark => Lintel.GetElementMark();

    /// <summary>
    ///     Зона (общий параметр p_Identity_Zone).
    /// </summary>
    public string? Zone => Lintel.get_Parameter(ParameterGuids.p_Identity_Zone)?.AsString();

    /// <summary>
    ///     Блок/секция (общий параметр p_Identity_Section).
    /// </summary>
    public string? Section => Lintel.get_Parameter(ParameterGuids.p_Identity_Section)?.AsString();

    /// <summary>
    ///     Отметка низа перемычки (INSTANCE_SILL_HEIGHT_PARAM).
    /// </summary>
    public double Height => Lintel.get_Parameter(BuiltInParameter.INSTANCE_SILL_HEIGHT_PARAM)?.AsDouble() ?? 0;

    /// <summary>
    ///     Id стадии создания.
    /// </summary>
    public ElementId PhaseId => Lintel.get_Parameter(BuiltInParameter.PHASE_CREATED)?.AsElementId()
                                ?? ElementId.InvalidElementId;

    /// <summary>
    ///     Конструктор модели перемычки.
    /// </summary>
    /// <param name="elem">Элемент Revit (должен быть FamilyInstance).</param>
    /// <exception cref="ArgumentException">Если элемент не является FamilyInstance.</exception>
    public LintelModel(Element elem) : base(elem)
    {
        if (elem is not FamilyInstance fi)
            throw new ArgumentException("Элемент не является перемычкой", nameof(elem));

        Lintel = fi;
        ElemType = fi.Symbol;
    }
}
