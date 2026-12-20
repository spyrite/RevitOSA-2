using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Components;

/// <summary>
///     Модель участка стены (между пересечениями/концами).
///     Содержит параметры участка, геометрию и связанные элементы.
///     Лист: зависит только от Revit API.
/// </summary>
public class WallRegionModel : RebarHostModel
{
    /// <summary>
    ///     Геометрия участка стены (ленивое вычисление).
    /// </summary>
    private WallRegionGeometry? _geometry;

    /// <summary>
    ///     Стена Revit, к которой принадлежит участок.
    /// </summary>
    public Wall Wall { get; }

    /// <summary>
    ///     Начальная точка участка.
    /// </summary>
    public XYZ StartPoint { get; }

    /// <summary>
    ///     Конечная точка участка.
    /// </summary>
    public XYZ EndPoint { get; }

    /// <summary>
    ///     Геометрия участка стены.
    /// </summary>
    public WallRegionGeometry Geometry => _geometry ??= new WallRegionGeometry(Wall, StartPoint, EndPoint);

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

    /// <summary>
    ///     Конструктор модели участка стены.
    /// </summary>
    /// <param name="element">Элемент Revit (должен быть стеной).</param>
    /// <param name="startPoint">Начальная точка участка.</param>
    /// <param name="endPoint">Конечная точка участка.</param>
    /// <exception cref="ArgumentNullException">Если element, startPoint или endPoint равны null.</exception>
    /// <exception cref="ArgumentException">Если элемент не является стеной.</exception>
    public WallRegionModel(Element element, XYZ startPoint, XYZ endPoint) : base(element)
    {
        if (element is not Wall wall)
            throw new ArgumentException("Элемент не является стеной", nameof(element));

        Wall = wall;
        StartPoint = startPoint ?? throw new ArgumentNullException(nameof(startPoint));
        EndPoint = endPoint ?? throw new ArgumentNullException(nameof(endPoint));
    }
}
