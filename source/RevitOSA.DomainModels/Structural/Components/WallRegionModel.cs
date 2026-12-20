using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Components;

/// <summary>
///     Модель участка стены (между пересечениями/концами/отверстиями).
///     Виртуальный хост — не самостоятельный элемент Revit, а часть стены.
///     Лист: зависит только от Revit API.
/// </summary>
/// <remarks>
///     Конструктор модели участка стены.
/// </remarks>
/// <param name="wall">Родительская стена.</param>
/// <param name="parentGeometry">Геометрия родительской стены.</param>
/// <param name="startPoint">Начальная точка участка.</param>
/// <param name="endPoint">Конечная точка участка.</param>
/// <exception cref="System.ArgumentNullException">Если любой из аргументов равен null.</exception>
public class WallRegionModel(Wall wall, WallGeometry parentGeometry, XYZ startPoint, XYZ endPoint) : RebarHostModel(wall)
{
    private WallRegionGeometry? _geometry;

    /// <summary>
    ///     Родительская стена.
    /// </summary>
    public Wall Wall { get; } = wall;

    /// <summary>
    ///     Геометрия участка.
    /// </summary>
    public override WallRegionGeometry Geometry => _geometry ??= new WallRegionGeometry(ParentWallGeometry, StartPoint, EndPoint);

    /// <summary>
    ///     Родительская геометрия стены.
    /// </summary>
    public WallGeometry ParentWallGeometry { get; } = parentGeometry;

    /// <summary>
    ///     Начальная точка участка.
    /// </summary>
    public XYZ StartPoint { get; } = startPoint;

    /// <summary>
    ///     Конечная точка участка.
    /// </summary>
    public XYZ EndPoint { get; } = endPoint;

    /// <summary>
    ///     Длина участка.
    /// </summary>
    public double Length => Geometry.Dims.L;

    /// <summary>
    ///     Высота участка.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Толщина участка.
    /// </summary>
    public double Thickness => Geometry.Dims.T;
}
