using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Extractors;
using RevitOSA.Common.Filters.ElementFilters;
using RevitOSA.Common.Tools;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RevitOSA.Common.Services;

/// <summary>
///     Сервис запросов элементов. Возвращает списки элементов/Id, не взаимодействуя с UI.
///     Лист: зависит только от Revit API.
/// </summary>
public static class ElementQueryService
{
    /// <summary>
    ///     Фильтрует Id элементов по заданному фильтру.
    /// </summary>
    public static List<ElementId> FilterElementIds(Document doc, IEnumerable<ElementId> elementIds, ElementFilter filter)
        => [.. elementIds.Where(id => filter.PassesFilter(doc.GetElement(id)))];

    /// <summary>
    ///     Фильтрует элементы по заданному фильтру.
    /// </summary>
    public static List<Element> FilterElements(Document doc, IEnumerable<ElementId> elementIds, ElementFilter filter)
        => [.. elementIds.Select(id => doc.GetElement(id)).Where(elem => elem != null && filter.PassesFilter(elem))];

    /// <summary>
    ///     Возвращает элементы документа, прошедшие фильтр.
    /// </summary>
    public static List<Element> GetElementsByFilter(Document doc, ElementFilter filter)
        => [.. new FilteredElementCollector(doc).WherePasses(filter).WhereElementIsNotElementType().ToElements()];

    /// <summary>
    ///     Возвращает Id элементов документа, прошедших фильтр.
    /// </summary>
    public static List<ElementId> GetElementIdsByFilter(Document doc, ElementFilter filter)
        => [.. new FilteredElementCollector(doc).WherePasses(filter).WhereElementIsNotElementType().ToElementIds()];

    /// <summary>
    ///     Возвращает элементы вида, прошедшие фильтр.
    /// </summary>
    public static List<Element> GetElementsByFilterInView(Document doc, ElementId viewId, ElementFilter filter)
        => [.. new FilteredElementCollector(doc, viewId).WherePasses(filter).WhereElementIsNotElementType().ToElements()];

    /// <summary>
    ///     Возвращает Id элементов вида, прошедших фильтр.
    /// </summary>
    public static List<ElementId> GetElementIdsByFilterInView(Document doc, ElementId viewId, ElementFilter filter)
        => [.. new FilteredElementCollector(doc, viewId).WherePasses(filter).WhereElementIsNotElementType().ToElementIds()];

    /// <summary>
    ///     Возвращает Id элементов, удовлетворяющих предикату.
    /// </summary>
    public static List<ElementId> GetElementIdsByPredicate(Document doc, IEnumerable<ElementId> elementIds, Func<Element, bool> predicate)
        => [.. elementIds.Where(id => predicate(doc.GetElement(id)))];

    /// <summary>
    ///     Возвращает железобетонные элементы (материал начинается с "Бетон").
    /// </summary>
    public static List<Element> GetConcreteElements(Document doc)
        => [.. new ConcreteExtractor(doc).ToElements()];

    /// <summary>
    ///     Возвращает Id железобетонных элементов.
    /// </summary>
    public static List<ElementId> GetConcreteElementIds(Document doc)
        => [.. new ConcreteExtractor(doc).ToElementIds()];

    /// <summary>
    ///     Возвращает железобетонные элементы вида.
    /// </summary>
    public static List<Element> GetConcreteElementsInView(Document doc, ElementId viewId)
        => [.. new ConcreteExtractor(doc, viewId).ToElements()];

    /// <summary>
    ///     Возвращает Id железобетонных элементов вида.
    /// </summary>
    public static List<ElementId> GetConcreteElementIdsInView(Document doc, ElementId viewId)
        => [.. new ConcreteExtractor(doc, viewId).ToElementIds()];

    /// <summary>
    ///     Возвращает железобетонные элементы из заданного набора.
    /// </summary>
    public static List<Element> GetConcreteElementsFromSet(Document doc, IEnumerable<ElementId> elementIds)
        => [.. new ConcreteExtractor(doc, [.. elementIds]).ToElements()];

    /// <summary>
    ///     Возвращает Id железобетонных элементов из заданного набора.
    /// </summary>
    public static List<ElementId> GetConcreteElementIdsFromSet(Document doc, IEnumerable<ElementId> elementIds)
        => [.. new ConcreteExtractor(doc, [.. elementIds]).ToElementIds()];

    /// <summary>
    ///     Возвращает Id элементов заданной категории.
    /// </summary>
    public static List<ElementId> GetElementIdsByCategory(Document doc, BuiltInCategory category)
        => GetElementIdsByFilter(doc, new ElementCategoryFilter(category));

    /// <summary>
    ///     Возвращает Id арматурных стержней, контейнеров и стержней в системах.
    /// </summary>
    public static List<ElementId> GetRebarsOrContainers(Document doc, IEnumerable<ElementId> elementIds)
        => [.. elementIds.Where(id => doc.GetElement(id) is Rebar or RebarContainer or RebarInSystem)];

    /// <summary>
    ///     Возвращает Id армированных хостов.
    /// </summary>
    public static List<ElementId> GetHostsReinforced(Document doc, IEnumerable<ElementId> elementIds)
        => [.. elementIds.Where(id => RebarHostTools.IsHostIsReinforced(doc.GetElement(id)))];

    /// <summary>
    ///     Возвращает Id хостов с одним контейнером (с учётом фрагментов) + сами контейнеры.
    /// </summary>
    public static List<ElementId> GetHRC(Document doc, IEnumerable<ElementId> elementIds)
    {
        List<Element> concrete = GetConcreteElementsFromSet(doc, elementIds);
        List<ElementId> containerIds = [.. elementIds.Where(id => doc.GetElement(id) is RebarContainer)];
        List<ElementId> hostIds = [.. concrete.Where(elem => RebarHostTools.IsHostIsReinforcedWithOneRCAndDetails(elem)).Select(elem => elem.Id)];
        hostIds.AddRange(containerIds);
        return hostIds;
    }

    /// <summary>
    ///     Возвращает экземпляры семейств из заданного набора.
    /// </summary>
    public static List<Element> GetFamilyInstances(Document doc, IEnumerable<ElementId> elementIds)
        => FilterElements(doc, elementIds, FamilyInstanceFilters.All);

    /// <summary>
    ///     По FamilySymbol находит первый экземпляр семейства в документе.
    /// </summary>
    public static List<Element> GetFamilyInstancesBySymbol(Document doc, IEnumerable<ElementId> elementIds)
    {
        List<Element> elems = [.. elementIds.Select(id => doc.GetElement(id)).Where(e => e != null)];
        List<FamilySymbol> syms = [.. elems.OfType<FamilySymbol>()];
        List<Element> result = [];
        foreach (FamilySymbol sym in syms)
        {
            ElementFilter filter = new FamilyInstanceFilter(doc, sym.Id);
            Element? first = new FilteredElementCollector(doc).WherePasses(filter).FirstElement();
            if (first != null) result.Add(first);
        }
        return result;
    }

    /// <summary>
    ///     Возвращает двери и окна из заданного набора.
    /// </summary>
    public static List<Element> GetDoorsOrWindows(Document doc, IEnumerable<ElementId> elementIds)
        => FilterElements(doc, elementIds, VoidFilters.Union);

    /// <summary>
    ///     Возвращает колонны и стены из заданного набора.
    /// </summary>
    public static List<Element> GetColumnsOrWalls(Document doc, IEnumerable<ElementId> elementIds)
    {
        ElementFilter filter = new LogicalOrFilter(StructureElementFilters.Columns, StructureElementFilters.Walls);
        return FilterElements(doc, elementIds, filter);
    }

    /// <summary>
    ///     Возвращает арматурные стержни из заданного набора.
    /// </summary>
    public static List<Element> GetRebars(Document doc, IEnumerable<ElementId> elementIds)
        => FilterElements(doc, elementIds, RebarFilters.Rebars);

    /// <summary>
    ///     Возвращает помещения из заданного набора.
    /// </summary>
    public static List<Element> GetRooms(Document doc, IEnumerable<ElementId> elementIds)
        => [.. elementIds.Select(id => doc.GetElement(id)).Where(elem => elem is Room)];

    /// <summary>
    ///     Возвращает один армированный хост (source) и список неармированных (targets).
    /// </summary>
    public static (Element? Source, List<Element> Targets) GetHostReinforcedAndHostsNonReinforced(Document doc, IEnumerable<ElementId> elementIds)
    {
        List<Element> concrete = GetConcreteElementsFromSet(doc, elementIds);
        Element? source = concrete.FirstOrDefault(elem => RebarHostTools.IsHostIsReinforced(elem));
        List<Element> targets = [.. concrete.Where(elem => !RebarHostTools.IsHostIsReinforced(elem))];
        return (source, targets);
    }

    /// <summary>
    ///     Возвращает один армированный хост (source) и все остальные (targets).
    /// </summary>
    public static (Element? Source, List<Element> Targets) GetHostReinforcedAndHosts(Document doc, IEnumerable<ElementId> elementIds)
    {
        List<Element> concrete = GetConcreteElementsFromSet(doc, elementIds);
        Element? source = concrete.FirstOrDefault(elem => RebarHostTools.IsHostIsReinforced(elem));
        List<Element> targets = source != null ? [.. concrete.Where(elem => elem.Id != source.Id)] : [];
        return (source, targets);
    }

    /// <summary>
    ///     Возвращает список армированных хостов (sources) и один неармированный (target).
    /// </summary>
    public static (List<Element> Sources, Element? Target) GetHostsReinforcedAndHostNonReinforced(Document doc, IEnumerable<ElementId> elementIds)
    {
        List<Element> concrete = GetConcreteElementsFromSet(doc, elementIds);
        List<Element> sources = [.. concrete.Where(elem => RebarHostTools.IsHostIsReinforced(elem))];
        Element? target = concrete.FirstOrDefault(elem => !RebarHostTools.IsHostIsReinforced(elem));
        return (sources, target);
    }

    /// <summary>
    ///     Возвращает один армированный хост (source) и один неармированный (target).
    /// </summary>
    public static (Element? Source, Element? Target) GetHostReinforcedAndHostNonReinforced(Document doc, IEnumerable<ElementId> elementIds)
    {
        List<Element> concrete = GetConcreteElementsFromSet(doc, elementIds);
        Element? source = concrete.FirstOrDefault(elem => RebarHostTools.IsHostIsReinforced(elem));
        Element? target = concrete.FirstOrDefault(elem => !RebarHostTools.IsHostIsReinforced(elem));
        return (source, target);
    }
}
