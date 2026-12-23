using RevitOSA.Common.Extensions;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;
using RevitOSA.DomainModels.Structural;

namespace RevitOSA.DomainModels.Architectural;

/// <summary>
///     Модель отверстия Revit (дверь/окно/проём).
///     Содержит параметры отверстия, геометрию и хост (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class VoidModel : ElementModelBase
{
    private VoidGeometry? _geometry;
    private RebarHostModel? _hostCache;

    /// <summary>
    ///     Отвёрстие Revit (FamilyInstance).
    /// </summary>
    public FamilyInstance Void { get; }

    /// <summary>
    ///     Тип отверстия (FamilySymbol).
    /// </summary>
    public FamilySymbol ElemType { get; }

    /// <summary>
    ///     Хост отверстия (стена/плита).
    /// </summary>
    public Element? Host { get; }

    /// <summary>
    ///     Модель хоста отверстия (ленивое вычисление).
    /// </summary>
    public RebarHostModel? HostCache => _hostCache ??= Host != null ? CreateHostModel(Host) : null;

    /// <summary>
    ///     Геометрия отверстия.
    /// </summary>
    public VoidGeometry Geometry => _geometry ??= new VoidGeometry(Void);

    /// <summary>
    ///     Флаг, является ли отверстие системным (отверстие, а не дверь/окно).
    /// </summary>
    public bool IsOpening => ElemType.FamilyName.Contains("Отверстие") || ElemType.FamilyName.Contains("Проем");

    /// <summary>
    ///     Марка отверстия.
    /// </summary>
    public string? Mark => Void.GetElementMark();

    /// <summary>
    ///     Высота отверстия.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Ширина отверстия.
    /// </summary>
    public double Width => Geometry.Dims.B;

    /// <summary>
    ///     Отметка нижней грани отверстия.
    /// </summary>
    public double ZBot => Geometry.Dims.ZBot;

    /// <summary>
    ///     Отметка верхней грани отверстия.
    /// </summary>
    public double ZTop => Geometry.Dims.ZTop;

    /// <summary>
    ///     Смещение низа отверстия от низа хоста (0, если хост не определён).
    /// </summary>
    public double OffsetFromHostBottom => HostCache?.Geometry != null ? ZBot - HostCache.Geometry.Dims.ZBot : 0;

    /// <summary>
    ///     Конструктор модели отверстия.
    /// </summary>
    /// <param name="elem">Элемент Revit (должен быть FamilyInstance).</param>
    /// <exception cref="ArgumentException">Если элемент не является FamilyInstance.</exception>
    public VoidModel(Element elem) : base(elem)
    {
        if (elem is not FamilyInstance fi)
            throw new ArgumentException("Элемент не является отверстием", nameof(elem));

        Void = fi;
        ElemType = fi.Symbol;
        Host = fi.Host;
    }

    /// <summary>
    ///     Создаёт модель хоста по типу элемента.
    /// </summary>
    /// <param name="host">Элемент-хост.</param>
    /// <returns>Модель хоста или null для неподдерживаемого типа.</returns>
    private static RebarHostModel? CreateHostModel(Element host) => host switch
    {
        Wall wall => new WallModel(wall),
        Floor floor => new SlabModel(floor),
        _ => null
    };
}
