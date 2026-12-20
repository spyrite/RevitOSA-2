using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Модель стены Revit.
///     Содержит параметры стены, геометрию и связанные элементы.
///     Лист: зависит только от Revit API.
/// </summary>
public class WallModel : RebarHostModel
{
    /// <summary>
    ///     Геометрия стены (ленивое вычисление).
    /// </summary>
    private WallGeometry? _geometry;

    /// <summary>
    ///     Стена Revit.
    /// </summary>
    public Wall Wall { get; }

    /// <summary>
    ///     Геометрия стены.
    /// </summary>
    public WallGeometry Geometry => _geometry ??= new WallGeometry(Wall);

    /// <summary>
    ///     Высота стены.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Толщина стены.
    /// </summary>
    public double Thickness => Geometry.Dims.T;

    /// <summary>
    ///     Длина стены.
    /// </summary>
    public double Length => Geometry.Dims.L;

    /// <summary>
    ///     Смещение от базового уровня.
    /// </summary>
    public double BaseOffset => Geometry.Dims.OffsetBot;

    /// <summary>
    ///     Смещение от верхнего уровня.
    /// </summary>
    public double TopOffset => Geometry.Dims.OffsetTop;

    /// <summary>
    ///     Отметка нижней грани стены.
    /// </summary>
    public double ZBot => Geometry.Dims.ZBot;

    /// <summary>
    ///     Отметка верхней грани стены.
    /// </summary>
    public double ZTop => Geometry.Dims.ZTop;

    /// <summary>
    ///     Id базового уровня стены.
    /// </summary>
    public ElementId BaseLevelId => Geometry.BaseLevelId;

    /// <summary>
    ///     Id верхнего уровня стены.
    /// </summary>
    public ElementId TopLevelId => Geometry.TopLevelId;

    /// <summary>
    ///     Базовый уровень стены.
    /// </summary>
    public Level? BaseLevel => Doc.GetElement(BaseLevelId) as Level;

    /// <summary>
    ///     Верхний уровень стены.
    /// </summary>
    public Level? TopLevel => Doc.GetElement(TopLevelId) as Level;

    /// <summary>
    ///     Тип стены.
    /// </summary>
    public WallType WallType => Wall.WallType;

    /// <summary>
    ///     Название типа стены.
    /// </summary>
    public string? WallTypeName => WallType.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM)?.AsString();

    /// <summary>
    ///     Марка стены.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);

    /// <summary>
    ///     Конструктор модели стены.
    /// </summary>
    /// <param name="element">Элемент Revit (должен быть стеной).</param>
    /// <exception cref="ArgumentNullException">Если element равен null.</exception>
    /// <exception cref="ArgumentException">Если элемент не является стеной.</exception>
    public WallModel(Element element) : base(element)
    {
        if (element is not Wall wall)
            throw new ArgumentException("Элемент не является стеной", nameof(element));

        Wall = wall;
    }
}
