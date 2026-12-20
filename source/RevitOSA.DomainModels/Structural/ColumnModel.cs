using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Модель колонны Revit.
///     Содержит параметры колонны, геометрию и связанные элементы.
///     Лист: зависит только от Revit API.
/// </summary>
public class ColumnModel : RebarHostModel
{
    /// <summary>
    ///     Геометрия колонны (ленивое вычисление).
    /// </summary>
    private ColumnGeometry? _geometry;

    /// <summary>
    ///     Колонна Revit (FamilyInstance).
    /// </summary>
    public FamilyInstance Column { get; }

    /// <summary>
    ///     Геометрия колонны.
    /// </summary>
    public ColumnGeometry Geometry => _geometry ??= new ColumnGeometry(Column);

    /// <summary>
    ///     Высота колонны.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Ширина колонны.
    /// </summary>
    public double Width => Geometry.Dims.T;

    /// <summary>
    ///     Длина колонны.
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
    ///     Отметка нижней грани колонны.
    /// </summary>
    public double ZBot => Geometry.Dims.ZBot;

    /// <summary>
    ///     Отметка верхней грани колонны.
    /// </summary>
    public double ZTop => Geometry.Dims.ZTop;

    /// <summary>
    ///     Id базового уровня колонны.
    /// </summary>
    public ElementId BaseLevelId => Geometry.BaseLevelId;

    /// <summary>
    ///     Id верхнего уровня колонны.
    /// </summary>
    public ElementId TopLevelId => Geometry.TopLevelId;

    /// <summary>
    ///     Базовый уровень колонны.
    /// </summary>
    public Level? BaseLevel => Doc.GetElement(BaseLevelId) as Level;

    /// <summary>
    ///     Верхний уровень колонны.
    /// </summary>
    public Level? TopLevel => Doc.GetElement(TopLevelId) as Level;

    /// <summary>
    ///     Тип семейства колонны.
    /// </summary>
    public FamilySymbol FamilySymbol => Column.Symbol;

    /// <summary>
    ///     Название типа колонны.
    /// </summary>
    public string? TypeName => FamilySymbol.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM)?.AsString();

    /// <summary>
    ///     Марка колонны.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);

    /// <summary>
    ///     Конструктор модели колонны.
    /// </summary>
    /// <param name="element">Элемент Revit (должен быть колонной).</param>
    /// <exception cref="ArgumentNullException">Если element равен null.</exception>
    /// <exception cref="ArgumentException">Если элемент не является колонной.</exception>
    public ColumnModel(Element element) : base(element)
    {
        if (element is not FamilyInstance familyInstance || !familyInstance.StructuralType.Equals(StructuralType.Column))
            throw new ArgumentException("Элемент не является колонной", nameof(element));

        Column = familyInstance;
    }
}
