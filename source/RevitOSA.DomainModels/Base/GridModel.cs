using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Base;

/// <summary>
///     Модель сетки Revit.
///     Содержит параметры сетки и геометрию (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class GridModel(Element elem) : ElementModelBase(elem)
{
    /// <summary>
    ///     Сетка Revit.
    /// </summary>
    public Grid Grid { get; } = elem is Grid g
        ? g
        : throw new System.ArgumentException("Элемент не является сеткой", nameof(elem));

    /// <summary>
    ///     Имя сетки.
    /// </summary>
    public string Name => Grid.Name;

    /// <summary>
    ///     Кривая сетки.
    /// </summary>
    public Curve Curve => Grid.Curve;

    /// <summary>
    ///     Направление сетки.
    /// </summary>
    public XYZ Direction => Grid.Curve is Line line ? line.Direction : XYZ.BasisX;

    /// <summary>
    ///     Начало сетки.
    /// </summary>
    public XYZ Origin => Grid.Curve.GetEndPoint(0);

    /// <summary>
    ///     Конец сетки.
    /// </summary>
    public XYZ End => Grid.Curve.GetEndPoint(1);

    /// <summary>
    ///     Марка сетки.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);
}
