using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.Tools;
namespace RevitOSA.Assistants;

/// <summary>
///     Ассистент арматурных контейнеров (RebarContainer).
///     Работает на транзакциях. Методы Assemble/Disassemble отложены до готовности Caching.
/// </summary>
public static class RebarContainerAssistant
{
    /// <summary>
    ///     Маппинг категорий хостов на имена типов контейнеров.
    /// </summary>
    private static readonly Dictionary<string, string> ContainerNames = new()
    {
        { "Несущие колонны", "Колонна" },
        { "Стены", "Диафрагма" },
        { "Каркас несущий", "Армирование балок" },
        { "Перекрытия", "Армирование плит" }
    };

    /// <summary>
    ///     Возвращает или создаёт тип контейнера по имени.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="containerTypeName">Имя типа контейнера.</param>
    /// <param name="inRunningMeters">Флаг учёта в погонных метрах.</param>
    /// <returns>Тип контейнера.</returns>
    public static RebarContainerType GetOrCreateContainerType(Document doc, string containerTypeName, bool inRunningMeters)
    {
        string suffix = inRunningMeters ? "_ПМ" : "";
        string fullName = containerTypeName + suffix;

        ElementId containerTypeId = RebarContainerType.GetOrCreateRebarContainerType(doc, fullName);
        if (doc.GetElement(containerTypeId) is not RebarContainerType containerType)
            containerType = doc.GetElement(RebarContainerType.GetOrCreateRebarContainerType(doc, containerTypeName)) as RebarContainerType
                ?? throw new InvalidOperationException($"Не удалось создать тип контейнера '{fullName}'");

        if (containerType.GetParameters("1П_Размер_В погонных метрах").Count > 0)
            containerType.GetParameters("1П_Размер_В погонных метрах")[0].Set(inRunningMeters ? 1 : 0);

        return containerType;
    }

    /// <summary>
    ///     Устанавливает параметры контейнера (раздел, стадия, марка, количество, масса, зона, наименование).
    /// </summary>
    /// <param name="container">Контейнер.</param>
    /// <param name="host">Хост контейнера.</param>
    /// <param name="partitionName">Наименование раздела.</param>
    /// <param name="containerTypeName">Наименование типа контейнера.</param>
    /// <param name="rebarsOnly">Только стержни (без площадного армирования).</param>
    public static void SetParameters(
        RebarContainer container,
        Element host,
        string partitionName,
        string containerTypeName,
        bool rebarsOnly = false)
    {
        
        container.PresentItemsAsSubelements = true;

        RebarContainerParameterManager overrideMan = container.GetParametersManager();
        overrideMan.ClearOverrides();
        ElementId partParId = container.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM).Id;
        overrideMan.AddOverride(partParId, partitionName);

        ElementId? phaseId = host.get_Parameter(BuiltInParameter.PHASE_CREATED)?.AsElementId();
        if (phaseId is not null && !container.get_Parameter(BuiltInParameter.PHASE_CREATED).IsReadOnly)
            container.get_Parameter(BuiltInParameter.PHASE_CREATED).Set(phaseId);

        // Марка конструкции
        string? hostMark = host.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.AsString();
        if (!string.IsNullOrEmpty(hostMark))
        {
            List<Parameter> pars = [.. container.GetParameters("1П_Марка конструкции")];
            if (pars.Count > 0 && !pars[0].IsReadOnly) pars[0].Set(hostMark);
        }

        // Количество
        double n = CalculateAmount(container);
        List<Parameter> qtyPars = [.. container.GetParameters("1П_Количество")];
        if (qtyPars.Count > 0 && !qtyPars[0].IsReadOnly) qtyPars[0].Set(n);

        // Масса
        double mass = CalculateMass(container);
        List<Parameter> massPars = [.. container.GetParameters("1П_Масса")];
        if (massPars.Count > 0 && !massPars[0].IsReadOnly) massPars[0].Set(mass);

        // Зона
        string? zone = host.get_Parameter(ParameterGuids.p_Identity_Zone)?.AsString();
        if (!string.IsNullOrEmpty(zone))
        {
            List<Parameter> zonePars = [.. container.GetParameters("1П_Зона")];
            if (zonePars.Count > 0 && !zonePars[0].IsReadOnly) zonePars[0].Set(zone);
        }

        // Наименование контейнера
        List<Parameter> namePars = [.. container.GetParameters("1Пп_Наименование контейнера")];
        if (namePars.Count > 0 && !namePars[0].IsReadOnly)
        {
            if (rebarsOnly && !string.IsNullOrEmpty(containerTypeName))
                namePars[0].Set(containerTypeName);
            else
                namePars[0].Set(containerTypeName);
        }
    }

    /// <summary>
    ///     Устанавливает марку контейнера (из сборки или настроек).
    /// </summary>
    /// <param name="container">Контейнер.</param>
    /// <param name="rebarsOnly">Только стержни.</param>
    /// <param name="defaultMark">Марка по умолчанию (из настроек).</param>
    public static void SetMark(RebarContainer container, bool rebarsOnly, string? defaultMark = null)
    {
        Document doc = container.Document;
        Element? parent = doc.GetElement(container.AssemblyInstanceId);

        if (parent is AssemblyInstance)
        {
            string? atMark = parent.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.AsString();
            if (!string.IsNullOrEmpty(atMark))
            {
                container.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.Set(atMark);
                container.get_Parameter(BuiltInParameter.REBAR_ELEM_SCHEDULE_MARK)?.Set(atMark);
            }
        }
        else if (rebarsOnly && !string.IsNullOrEmpty(defaultMark))
        {
            container.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.Set(defaultMark);
            container.get_Parameter(BuiltInParameter.REBAR_ELEM_SCHEDULE_MARK)?.Set(defaultMark);
        }
    }

    /// <summary>
    ///     Устанавливает новый хост для контейнеров.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="newHostId">Id нового хоста.</param>
    /// <param name="containerIds">Id контейнеров.</param>
    public static void SetNewHost(Document doc, ElementId newHostId, List<ElementId> containerIds)
    {
        foreach (ElementId containerId in containerIds)
        {
            if (doc.GetElement(containerId) is not RebarContainer container) continue;

            ElementId oldHostId = container.GetHostId();
            if (oldHostId == newHostId) continue;

            container.SetHostId(doc, newHostId);
        }
    }

    /// <summary>
    ///     Вычисляет количество единиц контейнера (для спецификации).
    /// </summary>
    /// <param name="container">Контейнер.</param>
    /// <returns>Количество.</returns>
    private static double CalculateAmount(RebarContainer container)
    {
        bool inMeters = container.GetParameters("1П_Размер_В погонных метрах").Count > 0
            && container.GetParameters("1П_Размер_В погонных метрах")[0].AsInteger() == 1;

        double amount = 1.0 / container.ItemsCount;
        if (inMeters && container.ItemsCount > 0)
        {
            RebarContainerItem firstItem = container.GetItem(0);
            List<Curve> curves = [.. firstItem.GetCenterlineCurves(false, true, true)];
            double totalLength = curves.Sum(c => c.Length);
            amount = System.Math.Round(totalLength * 304.8) / 1000.0 / container.ItemsCount;
        }
        return amount;
    }

    /// <summary>
    ///     Вычисляет массу контейнера (в кг).
    /// </summary>
    /// <param name="container">Контейнер.</param>
    /// <returns>Масса в кг.</returns>
    private static double CalculateMass(RebarContainer container)
    {
        double volume = 0;
        for (int i = 0; i < container.ItemsCount; i++)
            volume += container.GetItem(i).Volume;
        return 7850 * (volume * System.Math.Pow(304.8, 3)) / System.Math.Pow(10, 9);
    }
}
