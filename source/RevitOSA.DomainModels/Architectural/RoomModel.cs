using Autodesk.Revit.DB.Architecture;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Architectural;

/// <summary>
///     Модель помещения Revit.
///     Содержит параметры помещения и связанные элементы (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class RoomModel(Element elem) : ElementModelBase(elem)
{
    /// <summary>
    ///     Помещение Revit.
    /// </summary>
    public Room Room { get; } = elem is Room r
        ? r
        : throw new System.ArgumentException("Элемент не является помещением", nameof(elem));

    /// <summary>
    ///     Название помещения.
    /// </summary>
    public string? Name => Room.Name;

    /// <summary>
    ///     Номер помещения.
    /// </summary>
    public string? Number => Room.Number;

    /// <summary>
    ///     Площадь помещения.
    /// </summary>
    public double Area => Room.Area;

    /// <summary>
    ///     Объём помещения.
    /// </summary>
    public double Volume => Room.Volume;

    /// <summary>
    ///     Марка помещения.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);

    /// <summary>
    ///     Id уровня помещения.
    /// </summary>
    public ElementId LevelId => Room.LevelId;

    /// <summary>
    ///     Уровень помещения.
    /// </summary>
    public Level? Level => Doc.GetElement(LevelId) as Level;
}
