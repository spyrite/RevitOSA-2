using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Components;

/// <summary>
///     Модель пересечения стены с другим хостом.
///     Виртуальный хост — не самостоятельный элемент Revit.
///     Лист: зависит только от Revit API.
/// </summary>
/// <remarks>
///     Конструктор модели пересечения.
/// </remarks>
/// <param name="wall">Родительская стена.</param>
/// <param name="parentGeometry">Геометрия родительской стены.</param>
/// <param name="attachedGeometries">Геометрии примыкающих хостов.</param>
/// <param name="origin">Центральная точка пересечения.</param>
public class WallIntersectionModel(Wall wall, WallGeometry parentGeometry, List<GeometryBase> attachedGeometries, XYZ origin) : RebarHostModel(wall)
{
    private WallIntersectionGeometry? _geometry;

    /// <summary>
    ///     Родительская стена.
    /// </summary>
    public Wall Wall { get; } = wall;

    /// <summary>
    ///     Геометрия пересечения.
    /// </summary>
    public override WallIntersectionGeometry Geometry => _geometry ??= new WallIntersectionGeometry(ParentWallGeometry, AttachedGeometries, Origin);

    /// <summary>
    ///     Родительская геометрия стены.
    /// </summary>
    public WallGeometry ParentWallGeometry { get; } = parentGeometry;

    /// <summary>
    ///     Геометрии примыкающих хостов.
    /// </summary>
    public List<GeometryBase> AttachedGeometries { get; } = attachedGeometries;

    /// <summary>
    ///     Центральная точка пересечения в плане.
    /// </summary>
    public XYZ Origin { get; } = origin;

    /// <summary>
    ///     Длина пересечения (по оси X).
    /// </summary>
    public double Length => Geometry.Dims.L;

    /// <summary>
    ///     Высота пересечения.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Толщина пересечения (по оси Y).
    /// </summary>
    public double Thickness => Geometry.Dims.T;
}
