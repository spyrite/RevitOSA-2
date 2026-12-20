using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Components;

/// <summary>
///     Модель торца стены (для раскладки краевого армирования).
///     Виртуальный хост — не самостоятельный элемент Revit.
///     Лист: зависит только от Revit API.
/// </summary>
/// <remarks>
///     Конструктор модели торца.
/// </remarks>
/// <param name="wall">Родительская стена.</param>
/// <param name="parentGeometry">Геометрия родительской стены.</param>
/// <param name="origin">Начальная точка торца.</param>
/// <param name="xDir">Направление оси X торца.</param>
/// <param name="edgeLength">Длина торцевой зоны.</param>
public class WallEndModel(Wall wall, WallGeometry parentGeometry, XYZ origin, XYZ xDir, double edgeLength) : RebarHostModel(wall)
{
    private WallEndGeometry? _geometry;

    /// <summary>
    ///     Родительская стена.
    /// </summary>
    public Wall Wall { get; } = wall;

    /// <summary>
    ///     Геометрия торца.
    /// </summary>
    public override WallEndGeometry Geometry => _geometry ??= new WallEndGeometry(ParentWallGeometry, Origin, XDir, EdgeLength);

    /// <summary>
    ///     Родительская геометрия стены.
    /// </summary>
    public WallGeometry ParentWallGeometry { get; } = parentGeometry;

    /// <summary>
    ///     Начальная точка торца.
    /// </summary>
    public XYZ Origin { get; } = origin;

    /// <summary>
    ///     Направление оси X торца.
    /// </summary>
    public XYZ XDir { get; } = xDir;

    /// <summary>
    ///     Длина торцевой зоны (из настроек армирования).
    /// </summary>
    public double EdgeLength { get; } = edgeLength;

    /// <summary>
    ///     Длина торцевой зоны.
    /// </summary>
    public double Length => Geometry.Dims.L;

    /// <summary>
    ///     Высота торца.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Толщина торца.
    /// </summary>
    public double Thickness => Geometry.Dims.T;
}
