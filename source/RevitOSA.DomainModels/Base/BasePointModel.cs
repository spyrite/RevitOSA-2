using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Base;

/// <summary>
///     Модель базовой точки проекта Revit.
///     Содержит параметры базовой точки (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class BasePointModel(Element elem) : ElementModelBase(elem)
{
    /// <summary>
    ///     Базовая точка проекта Revit.
    /// </summary>
    public BasePoint BasePoint { get; } = elem is BasePoint bp
        ? bp
        : throw new System.ArgumentException("Элемент не является базовой точкой", nameof(elem));

    /// <summary>
    ///     Позиция базовой точки.
    /// </summary>
    public XYZ Position => BasePoint.Position;

    /// <summary>
    ///     Shared-позиция базовой точки.
    /// </summary>
    public XYZ SharedPosition => BasePoint.SharedPosition;

    /// <summary>
    ///     Флаг, является ли базовая точка shared.
    /// </summary>
    public bool IsShared => BasePoint.IsShared;

    /// <summary>
    ///     Марка базовой точки.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);
}
