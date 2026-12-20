using Autodesk.Revit.DB;
using JetBrains.Annotations;

namespace RevitOSA.DomainModels.Abstractions;

/// <summary>
///     Базовый класс для всех моделей элементов Revit.
///     Хранит ссылку на элемент, документ, Id и предоставляет хелперы для чтения параметров.
///     Лист: зависит только от Revit API.
/// </summary>
public abstract class ElementModelBase(Element element)
{
    /// <summary>
    ///     Элемент Revit, который оборачивает модель.
    /// </summary>
    protected Element Element { get; } = element ?? throw new ArgumentNullException(nameof(element));

    /// <summary>
    ///     Документ Revit, в котором находится элемент.
    /// </summary>
    public Document Doc => Element.Document;

    /// <summary>
    ///     Id элемента.
    /// </summary>
    public ElementId Id => Element.Id;

    /// <summary>
    ///     Возвращает строковое значение параметра по BuiltInParameter.
    /// </summary>
    /// <param name="builtInParameter">BuiltInParameter параметра.</param>
    /// <returns>Строковое значение параметра или null, если параметр не найден или не имеет значения.</returns>
    protected string? GetString(BuiltInParameter builtInParameter)
    {
        Parameter? parameter = Element.get_Parameter(builtInParameter);
        return parameter?.HasValue == true ? parameter.AsString() : null;
    }

    /// <summary>
    ///     Возвращает числовое значение параметра по BuiltInParameter.
    /// </summary>
    /// <param name="builtInParameter">BuiltInParameter параметра.</param>
    /// <returns>Числовое значение параметра или null, если параметр не найден или не имеет значения.</returns>
    protected double? GetDouble(BuiltInParameter builtInParameter)
    {
        Parameter? parameter = Element.get_Parameter(builtInParameter);
        return parameter?.HasValue == true ? parameter.AsDouble() : null;
    }

    /// <summary>
    ///     Возвращает целочисленное значение параметра по BuiltInParameter.
    /// </summary>
    /// <param name="builtInParameter">BuiltInParameter параметра.</param>
    /// <returns>Целочисленное значение параметра или null, если параметр не найден или не имеет значения.</returns>
    protected int? GetInt(BuiltInParameter builtInParameter)
    {
        Parameter? parameter = Element.get_Parameter(builtInParameter);
        return parameter?.HasValue == true ? parameter.AsInteger() : null;
    }

    /// <summary>
    ///     Возвращает ElementId параметра по BuiltInParameter.
    /// </summary>
    /// <param name="builtInParameter">BuiltInParameter параметра.</param>
    /// <returns>ElementId параметра или null, если параметр не найден или не имеет значения.</returns>
    protected ElementId? GetElementId(BuiltInParameter builtInParameter)
    {
        Parameter? parameter = Element.get_Parameter(builtInParameter);
        return parameter?.HasValue == true ? parameter.AsElementId() : null;
    }

    /// <summary>
    ///     Возвращает элемент по Id параметра.
    /// </summary>
    /// <param name="builtInParameter">BuiltInParameter параметра, содержащего Id элемента.</param>
    /// <returns>Элемент Revit или null, если параметр не найден или Id невалиден.</returns>
    protected Element? GetElement(BuiltInParameter builtInParameter)
    {
        ElementId? elementId = GetElementId(builtInParameter);
        return elementId != null && elementId != ElementId.InvalidElementId ? Doc.GetElement(elementId) : null;
    }
}
