using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Base;

/// <summary>
///     Модель опорной плоскости Revit.
///     Содержит параметры опорной плоскости (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class ReferencePlaneModel(Element elem) : ElementModelBase(elem)
{
    /// <summary>
    ///     Опорная плоскость Revit.
    /// </summary>
    public ReferencePlane ReferencePlane { get; } = elem is ReferencePlane rp
        ? rp
        : throw new System.ArgumentException("Элемент не является опорной плоскостью", nameof(elem));

    /// <summary>
    ///     Имя опорной плоскости.
    /// </summary>
    public string Name => ReferencePlane.Name;

    /// <summary>
    ///     Начало опорной плоскости.
    /// </summary>
    public XYZ BubbleEnd => ReferencePlane.BubbleEnd;

    /// <summary>
    ///     Конец опорной плоскости.
    /// </summary>
    public XYZ FreeEnd => ReferencePlane.FreeEnd;

    /// <summary>
    ///     Марка опорной плоскости.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);
}
