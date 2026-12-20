namespace RevitOSA.DomainModels.Abstractions;

/// <summary>
///     Сторона элемента (низ/верх).
///     Лист: зависит только от Revit API.
/// </summary>
public enum Side
{
    Bottom,
    Top
}

/// <summary>
///     Тип участка стены (по колонне или по стене).
///     Лист: зависит только от Revit API.
/// </summary>
public enum WallRegionType
{
    Column,
    Wall
}
