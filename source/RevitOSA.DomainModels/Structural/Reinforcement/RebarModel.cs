using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Parameters;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Reinforcement;

/// <summary>
///     Модель существующего арматурного стержня (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class RebarModel : ElementModelBase
{
    private RebarBarType? _barType;
    private RebarShape? _shape;
    private List<RebarHookType>? _hookTypes;
#if REVIT2026_OR_GREATER
    private List<RebarTerminationOrientation>? _hookOrients;
#else
    private List<RebarHookOrientation>? _hookOrients;
#endif
    private List<double>? _hookAngles;
    private Element? _host;
    private List<Curve>? _centerLines;
    private List<List<Curve>>? _centerLineSets;

    /// <summary>
    ///     Арматурный стержень Revit.
    /// </summary>
    public Rebar Rebar { get; }

    /// <summary>
    ///     Конструктор модели стержня.
    /// </summary>
    /// <param name="element">Элемент Revit (должен быть Rebar).</param>
    /// <exception cref="System.ArgumentNullException">Если element равен null.</exception>
    /// <exception cref="System.ArgumentException">Если элемент не является арматурным стержнем.</exception>
    public RebarModel(Element element) : base(element)
    {
        if (element is not Rebar rebar)
            throw new System.ArgumentException("Элемент не является арматурным стержнем", nameof(element));
        Rebar = rebar;
    }

    /// <summary>
    ///     Тип арматурного стержня.
    /// </summary>
    public RebarBarType BarType => _barType ??= (RebarBarType)Doc.GetElement(Rebar.GetTypeId());

    /// <summary>
    ///     Диаметр стержня (в футах).
    /// </summary>
    public double Diameter => BarType.BarNominalDiameter;

    /// <summary>
    ///     Стиль арматуры (Standard/StirrupTie).
    /// </summary>
    public RebarStyle Style => Shape.RebarStyle;

    /// <summary>
    ///     Правило раскладки.
    /// </summary>
    public RebarLayoutRule LayoutRule => Rebar.LayoutRule;

    /// <summary>
    ///     Количество стержней в раскладке.
    /// </summary>
    public int Quantity => Rebar.Quantity;

    /// <summary>
    ///     Максимальный шаг раскладки (в футах).
    /// </summary>
    public double MaxSpacing => Rebar.MaxSpacing;

    /// <summary>
    ///     Нормаль к плоскости раскладки.
    /// </summary>
    public XYZ Normal => Rebar.GetShapeDrivenAccessor().Normal;

    /// <summary>
    ///     Форма стержня.
    /// </summary>
    public RebarShape Shape => _shape ??= (RebarShape)Doc.GetElement(Rebar.GetShapeId());

    /// <summary>
    ///     Флаг простого стержня (одна линия, без крюков).
    /// </summary>
    public bool IsSimple => Shape.SimpleLine && HookTypes.All(ht => ht == null);

    /// <summary>
    ///     Типы крюков (2 штуки: начало и конец).
    /// </summary>
    public List<RebarHookType> HookTypes => _hookTypes ??=
    [
        (RebarHookType)Doc.GetElement(Rebar.GetHookTypeId(0)),
        (RebarHookType)Doc.GetElement(Rebar.GetHookTypeId(1))
    ];

    /// <summary>
    ///     Ориентации крюков (R2026+: RebarTerminationOrientation, R2025: RebarHookOrientation).
    /// </summary>
#if REVIT2026_OR_GREATER
    public List<RebarTerminationOrientation> HookOrients => _hookOrients ??=
    [Rebar.GetTerminationOrientation(0), Rebar.GetTerminationOrientation(1)];
#else
    public List<RebarHookOrientation> HookOrients => _hookOrients ??=
    [Rebar.GetHookOrientation(0), Rebar.GetHookOrientation(1)];
#endif

    /// <summary>
    ///     Углы поворота крюков.
    /// </summary>
    public List<double> HookAngles => _hookAngles ??=
    [
#if REVIT2026_OR_GREATER
        Rebar.GetTerminationRotationAngle(0),
        Rebar.GetTerminationRotationAngle(1)
#else
        Rebar.GetHookRotationAngle(0),
        Rebar.GetHookRotationAngle(1)
#endif
    ];

    /// <summary>
    ///     Хост стержня.
    /// </summary>
    public Element Host => _host ??= Doc.GetElement(Rebar.GetHostId());

    /// <summary>
    ///     Id стадии создания.
    /// </summary>
    public ElementId PhaseId => Host.get_Parameter(BuiltInParameter.PHASE_CREATED)?.AsElementId()
                                ?? ElementId.InvalidElementId;

    /// <summary>
    ///     Раздел (Partition) стержня.
    /// </summary>
    public string? Partition => Rebar.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.AsString();

    /// <summary>
    ///     Осевые линии стержня (первый набор).
    /// </summary>
    public List<Curve> CenterLines => _centerLines ??=
        [.. Rebar.GetTransformedCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0)];

    /// <summary>
    ///     Все наборы осевых линий (для многопланарных стержней).
    /// </summary>
    public List<List<Curve>> CenterLineSets => _centerLineSets ??=
        [.. Enumerable.Range(0, Rebar.Quantity).Select(i => Rebar.GetTransformedCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, i).ToList())];

    /// <summary>
    ///     Объём стержня (в кубических футах).
    /// </summary>
    public double Volume => Rebar.Volume;

    /// <summary>
    ///     Флаг учёта в погонных метрах (из параметра BarType p_Dims_InRunningMeters).
    /// </summary>
    public bool InRunningMeters
    {
        get
        {
            Parameter? par = BarType.get_Parameter(ParameterGuids.p_Dims_InRunningMeters);
            return par is { HasValue: true } && par.AsInteger() == 1;
        }
    }

    /// <summary>
    ///     Id сборки, если стержень входит в сборку.
    /// </summary>
    public ElementId AssemblyInstanceId => Rebar.AssemblyInstanceId;

    /// <summary>
    ///     Имя сборки, если стержень входит в сборку.
    /// </summary>
    public string? AssemblyName => AssemblyInstanceId != ElementId.InvalidElementId
        ? Doc.GetElement(AssemblyInstanceId)?.Name
        : null;

    /// <summary>
    ///     Марка сборки (ATMark), если стержень входит в сборку.
    /// </summary>
    public string? AssemblyMark
    {
        get
        {
            if (AssemblyInstanceId == ElementId.InvalidElementId) return null;
            Element? ai = Doc.GetElement(AssemblyInstanceId);
            if (ai == null) return null;
            Element? at = Doc.GetElement(ai.GetTypeId());
            return at?.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID)?.AsString();
        }
    }

    /// <summary>
    ///     Id родительского элемента (сборки или хоста).
    /// </summary>
    public ElementId ParentId => AssemblyInstanceId != ElementId.InvalidElementId
        ? AssemblyInstanceId
        : Host.Id;
}
