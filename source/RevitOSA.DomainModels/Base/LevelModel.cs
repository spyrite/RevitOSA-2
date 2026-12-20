using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Base;

/// <summary>
///     Модель уровня Revit.
///     Содержит параметры уровня (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class LevelModel(Element elem) : ElementModelBase(elem)
{
    /// <summary>
    ///     Уровень Revit.
    /// </summary>
    public Level Level { get; } = elem is Level l
        ? l
        : throw new System.ArgumentException("Элемент не является уровнем", nameof(elem));

    /// <summary>
    ///     Имя уровня.
    /// </summary>
    public string Name => Level.Name;

    /// <summary>
    ///     Отметка уровня.
    /// </summary>
    public double Elevation => Level.Elevation;

    /// <summary>
    ///     Марка уровня.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);
}
