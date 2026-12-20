using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Parameters;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural.Reinforcement;

/// <summary>
///     Модель существующего арматурного контейнера (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class RebarContainerModel : ElementModelBase
{
    private RebarContainerType? _containerType;
    private Element? _host;

    /// <summary>
    ///     Арматурный контейнер Revit.
    /// </summary>
    public RebarContainer Container { get; }

    /// <summary>
    ///     Конструктор модели контейнера.
    /// </summary>
    /// <param name="element">Элемент Revit (должен быть RebarContainer).</param>
    /// <exception cref="System.ArgumentNullException">Если element равен null.</exception>
    /// <exception cref="System.ArgumentException">Если элемент не является арматурным контейнером.</exception>
    public RebarContainerModel(Element element) : base(element)
    {
        if (element is not RebarContainer container)
            throw new System.ArgumentException("Элемент не является арматурным контейнером", nameof(element));
        Container = container;
    }

    /// <summary>
    ///     Тип контейнера.
    /// </summary>
    public RebarContainerType ContainerType => _containerType ??= (RebarContainerType)Doc.GetElement(Container.GetTypeId());

    /// <summary>
    ///     Название типа контейнера.
    /// </summary>
    public string? TypeName => ContainerType.get_Parameter(BuiltInParameter.ALL_MODEL_TYPE_NAME)?.AsString();

    /// <summary>
    ///     Марка контейнера.
    /// </summary>
    public string? Mark
    {
        get
        {
            Parameter? par = Container.get_Parameter(BuiltInParameter.ALL_MODEL_MARK);
            return par is { HasValue: true } ? par.AsString() : null;
        }
    }

    /// <summary>
    ///     Хост контейнера.
    /// </summary>
    public Element Host => _host ??= Doc.GetElement(Container.GetHostId());

    /// <summary>
    ///     Id стадии создания.
    /// </summary>
    public ElementId PhaseId => Container.get_Parameter(BuiltInParameter.PHASE_CREATED)?.AsElementId()
                                ?? ElementId.InvalidElementId;

    /// <summary>
    ///     Зона контейнера (общий параметр p_Identity_Zone).
    /// </summary>
    public string? Zone => Container.get_Parameter(ParameterGuids.p_Identity_Zone)?.AsString();

    /// <summary>
    ///     Флаг учёта в погонных метрах (из параметра ContainerType p_Dims_InRunningMeters).
    /// </summary>
    public bool InMeters
    {
        get
        {
            Parameter? par = ContainerType.get_Parameter(ParameterGuids.p_Dims_InRunningMeters);
            return par is { HasValue: true } && par.AsInteger() == 1;
        }
    }

    /// <summary>
    ///     Количество элементов в контейнере.
    /// </summary>
    public int ItemsCount => Container.ItemsCount;

    /// <summary>
    ///     Id сборки, если контейнер входит в сборку.
    /// </summary>
    public ElementId AssemblyInstanceId => Container.AssemblyInstanceId;

    /// <summary>
    ///     Имя сборки, если контейнер входит в сборку.
    /// </summary>
    public string? AssemblyName => AssemblyInstanceId != ElementId.InvalidElementId
        ? Doc.GetElement(AssemblyInstanceId)?.Name
        : null;

    /// <summary>
    ///     BoundingBox контейнера.
    /// </summary>
    public BoundingBoxXYZ? BoundingBox => Container.get_BoundingBox(Doc.ActiveView);

    /// <summary>
    ///     Центр контейнера (середина диагонали BoundingBox).
    /// </summary>
    public XYZ Center
    {
        get
        {
            BoundingBoxXYZ? bbox = BoundingBox;
            if (bbox == null) return XYZ.Zero;
            Transform transform = bbox.Transform;
            return Line.CreateBound(transform.OfPoint(bbox.Min), transform.OfPoint(bbox.Max)).Evaluate(0.5, true);
        }
    }

    /// <summary>
    ///     Общий объём всех элементов контейнера (в кубических футах).
    /// </summary>
    public double TotalVolume
    {
        get
        {
            double volume = 0;
            for (int i = 0; i < Container.ItemsCount; i++)
                volume += Container.GetItem(i).Volume;
            return volume;
        }
    }

    /// <summary>
    ///     Масса контейнера (в кг), исходя из плотности стали 7850 кг/м³.
    /// </summary>
    public double Mass => 7850 * (TotalVolume * System.Math.Pow(304.8, 3)) / System.Math.Pow(10, 9);

    /// <summary>
    ///     Количество единиц (для спецификации). Если InMeters — длина первого элемента в метрах / ItemsCount.
    /// </summary>
    public double Amount
    {
        get
        {
            double amount = 1.0 / Container.ItemsCount;
            if (InMeters && Container.ItemsCount > 0)
            {
                RebarContainerItem firstItem = Container.GetItem(0);
                List<Curve> curves = [.. firstItem.GetCenterlineCurves(false, true, true)];
                double totalLength = curves.Sum(c => c.Length);
                amount = System.Math.Round(totalLength * 304.8) / 1000.0 / Container.ItemsCount;
            }
            return amount;
        }
    }

    /// <summary>
    ///     Название раздела (Partition) для спецификации.
    ///     Формируется по типу хоста: "03_Каркасы" + "_BxH(h)" для FamilyInstance-хостов.
    /// </summary>
    public string PartitionName
    {
        get
        {
            string suffix = "";
            if (Host is FamilyInstance fi)
            {
                Parameter? parB = fi.Symbol.get_Parameter(ParameterGuids.p_Dims_Width);
                Parameter? parH = fi.Symbol.get_Parameter(ParameterGuids.p_Dims_Height);
                if (parB is { HasValue: true } && parH is { HasValue: true })
                    suffix = $"_{parB.AsValueString()}x{parH.AsValueString()}(h)";
            }
            return "03_Каркасы" + suffix;
        }
    }
}
