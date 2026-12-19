using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI.Selection;
using RevitOSA.Common.Filters.ElementFilters;
using RevitOSA.Common.Filters.SelectionFilters;
using RevitOSA.Common.Tools;

namespace RevitOSA.Common.Services;

/// <summary>
///     Сервис выделения элементов в UI. Подсвечивает элементы через Selection,
///     делегируя сборку Id в ElementQueryService.
///     Требует RevitAPIUI (ISelectionFilter, Selection, Reference).
/// </summary>
public static class SelectionService
{
    #region Базовые UI-методы

    /// <summary>
    ///     Выбирает элементы без фильтра.
    /// </summary>
    public static List<ElementId> PickElements(Selection selection, string prompt)
    {
        List<Reference> refs = [.. selection.PickObjects(ObjectType.Element, prompt)];
        return [.. refs.Select(r => r.ElementId)];
    }

    /// <summary>
    ///     Выбирает элементы с фильтром.
    /// </summary>
    public static List<ElementId> PickElements(Selection selection, ISelectionFilter filter, string prompt)
    {
        List<Reference> refs = [.. selection.PickObjects(ObjectType.Element, filter, prompt)];
        return [.. refs.Select(r => r.ElementId)];
    }

    /// <summary>
    ///     Выбирает один элемент с фильтром.
    /// </summary>
    public static ElementId PickElement(Selection selection, ISelectionFilter filter, string prompt)
        => selection.PickObject(ObjectType.Element, filter, prompt).ElementId;

    /// <summary>
    ///     Выделяет элементы в документе по фильтру.
    /// </summary>
    public static void SetElementIdsByFilter(Document doc, Selection selection, ElementFilter filter)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByFilter(doc, filter));

    /// <summary>
    ///     Выделяет элементы вида по фильтру.
    /// </summary>
    public static void SetElementIdsByFilterInView(Document doc, Selection selection, ElementId viewId, ElementFilter filter)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByFilterInView(doc, viewId, filter));

    /// <summary>
    ///     Выделяет железобетонные элементы документа.
    /// </summary>
    public static void SetConcreteElementIds(Document doc, Selection selection)
        => selection.SetElementIds(ElementQueryService.GetConcreteElementIds(doc));

    /// <summary>
    ///     Выделяет железобетонные элементы вида.
    /// </summary>
    public static void SetConcreteElementIdsInView(Document doc, Selection selection, ElementId viewId)
        => selection.SetElementIds(ElementQueryService.GetConcreteElementIdsInView(doc, viewId));

    /// <summary>
    ///     Выделяет железобетонные элементы из заданного набора.
    /// </summary>
    public static void SetConcreteElementIdsFromSet(Document doc, Selection selection, IEnumerable<ElementId> elementIds)
        => selection.SetElementIds(ElementQueryService.GetConcreteElementIdsFromSet(doc, elementIds));

    /// <summary>
    ///     Выделяет конструктивные элементы.
    /// </summary>
    public static void SetStructureElementIds(Document doc, Selection selection)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByFilter(doc, StructureElementFilters.Union));

    /// <summary>
    ///     Выделяет армированные хосты.
    /// </summary>
    public static void SetReinforcedHostElementIds(Document doc, Selection selection)
    {
        List<ElementId> allHostIds = ElementQueryService.GetElementIdsByFilter(doc, StructureElementFilters.Union);
        List<ElementId> reinforcedIds = ElementQueryService.GetElementIdsByPredicate(doc, allHostIds, RebarHostTools.IsHostIsReinforced);
        selection.SetElementIds(reinforcedIds);
    }

    /// <summary>
    ///     Выделяет элементы заданной категории.
    /// </summary>
    public static void SetElementIdsByCategory(Document doc, Selection selection, BuiltInCategory category)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByCategory(doc, category));

    /// <summary>
    ///     Выделяет проёмы (окна и двери).
    /// </summary>
    public static void SetVoidElementIds(Document doc, Selection selection)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByFilter(doc, VoidFilters.Union));

    /// <summary>
    ///     Выделяет экземпляры семейств.
    /// </summary>
    public static void SetFamilyInstanceElementIds(Document doc, Selection selection)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByFilter(doc, FamilyInstanceFilters.All));

    /// <summary>
    ///     Выделяет арматурные элементы.
    /// </summary>
    public static void SetRebarElementIds(Document doc, Selection selection)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByFilter(doc, RebarFilters.All));

    /// <summary>
    ///     Выделяет арматурные стержни.
    /// </summary>
    public static void SetRebarOnlyElementIds(Document doc, Selection selection)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByFilter(doc, RebarFilters.Rebars));

    /// <summary>
    ///     Выделяет арматурные контейнеры.
    /// </summary>
    public static void SetRebarContainerElementIds(Document doc, Selection selection)
        => selection.SetElementIds(ElementQueryService.GetElementIdsByFilter(doc, RebarFilters.Containers));

    /// <summary>
    ///     Добавляет элементы к текущему выделению.
    /// </summary>
    public static void AddElementIdsToSelection(Selection selection, IEnumerable<ElementId> elementIds)
    {
        List<ElementId> ids = [.. selection.GetElementIds()];
        ids.AddRange(elementIds);
        selection.SetElementIds([.. ids.Distinct()]);
    }

    /// <summary>
    ///     Удаляет элементы из текущего выделения.
    /// </summary>
    public static void RemoveElementIdsFromSelection(Selection selection, IEnumerable<ElementId> elementIds)
    {
        List<ElementId> ids = [.. selection.GetElementIds()];
        ids.RemoveAll(id => elementIds.Contains(id));
        selection.SetElementIds(ids);
    }

    /// <summary>
    ///     Инвертирует выделение.
    /// </summary>
    public static void InvertSelection(Document doc, Selection selection, ElementFilter? filter = null)
    {
        filter ??= new ElementClassFilter(typeof(Element));
        List<ElementId> allIds = ElementQueryService.GetElementIdsByFilter(doc, filter);
        HashSet<ElementId> currentIds = [.. selection.GetElementIds()];
        List<ElementId> invertedIds = [.. allIds.Where(id => !currentIds.Contains(id))];
        selection.SetElementIds(invertedIds);
    }

    #endregion

    #region UI-методы с фильтрами (PickObject/PickObjects)

    /// <summary>
    ///     Выбирает колонны или стены.
    /// </summary>
    public static List<ElementId> PickColumnsOrWalls(Selection selection)
        => PickElements(selection, new ColumnOrWallSelectionFilter(), "Выберите одну или несколько колонн или стен");

    /// <summary>
    ///     Выбирает один хост.
    /// </summary>
    public static ElementId PickHost(Selection selection)
        => PickElement(selection, new HostSelectionFilter(), "Выберите один хост для арматурного контейнера");

    /// <summary>
    ///     Выбирает один или несколько хостов.
    /// </summary>
    public static List<ElementId> PickHosts(Selection selection)
        => PickElements(selection, new HostSelectionFilter(), "Выберите один или несколько хостов");

    /// <summary>
    ///     Выбирает армированные хосты.
    /// </summary>
    public static List<ElementId> PickHostsReinforced(Selection selection)
        => PickElements(selection, new HostReinforcedSelectionFilter(),
            "Выберите один или несколько хостов с размещенной внутри хоста арматурой категорий 'Несущая арматура' и(или) 'Армирование по площади'");

    /// <summary>
    ///     Выбирает хосты с одним контейнером или сами контейнеры.
    /// </summary>
    public static List<ElementId> PickHRC(Selection selection)
        => PickElements(selection, new HRCCombinedSelectionFilter(), "Выберите один или несколько: хостов, арматурных контейнеров");

    /// <summary>
    ///     Выбирает армированные хосты, сборки из стержней или отдельные стержни.
    /// </summary>
    public static List<ElementId> PickHAIR(Selection selection)
        => PickElements(selection, new HAIRCombinedSelectionFilter(),
            "Выберите один или несколько: хостов, отдельных стержней или сборок из арматурных стержней");

    /// <summary>
    ///     Выбирает арматурные стержни или контейнеры.
    /// </summary>
    public static List<ElementId> PickRebarsOrContainers(Selection selection)
        => PickElements(selection, new RebarOrContainerSelectionFilter(), "Выберите один или несколько арматурных стержней или контейнеров");

    /// <summary>
    ///     Выбирает арматурные контейнеры.
    /// </summary>
    public static List<ElementId> PickRebarContainer(Selection selection)
        => PickElements(selection, new RebarContainerSelectionFilter(), "Выберите один или несколько арматурных контейнеров");

    /// <summary>
    ///     Выбирает арматурные стержни/контейнеры, затем один хост (два шага).
    /// </summary>
    public static (List<ElementId> Containers, ElementId Host) PickRebarsOrContainersThenHost(Selection selection)
    {
        List<ElementId> containers = PickRebarsOrContainers(selection);
        ElementId host = PickHost(selection);
        return (containers, host);
    }

    /// <summary>
    ///     Выбирает арматурные контейнеры, затем один хост (два шага).
    /// </summary>
    public static (List<ElementId> Containers, ElementId Host) PickRebarContainerThenHost(Selection selection)
    {
        List<ElementId> containers = PickRebarContainer(selection);
        ElementId host = PickHost(selection);
        return (containers, host);
    }

    /// <summary>
    ///     Выбирает конструктивные элементы.
    /// </summary>
    public static List<ElementId> PickStructureElements(Selection selection)
        => PickElements(selection, new StructureElementSelectionFilter(), "Выберите один или несколько элементов-конструкций");

    #endregion

    #region UI-методы с возвратом элементов (SetElems-аналоги)

    /// <summary>
    ///     Выбирает экземпляры семейств.
    /// </summary>
    public static List<Element> PickFamilyInstances(Document doc, Selection selection)
    {
        List<ElementId> ids = PickElements(selection, new FamilyInstanceSelectionFilter(),
            "Выберите один или несколько экземпляров загружаемых семейств");
        return [.. ids.Select(id => doc.GetElement(id)).Where(e => e != null)];
    }

    /// <summary>
    ///     Выбирает двери или окна.
    /// </summary>
    public static List<Element> PickDoorsOrWindows(Document doc, Selection selection)
    {
        List<ElementId> ids = PickElements(selection, new DoorsOrWindowsSelectionFilter(),
            "Выберите один или несколько окон или дверей");
        return [.. ids.Select(id => doc.GetElement(id)).Where(e => e != null)];
    }

    /// <summary>
    ///     Выбирает армированный хост, затем неармированные хосты (два шага).
    /// </summary>
    public static (Element Source, List<Element> Targets) PickHostReinforcedThenHostsNonReinforced(Document doc, Selection selection)
    {
        ElementId sourceId = PickElement(selection, new HostReinforcedSelectionFilter(),
            "Выберите один хост с размещенной внутри хоста арматурой категорий 'Несущая арматура' и(или) 'Армирование по площади'");
        Element source = doc.GetElement(sourceId)!;
        List<ElementId> targetIds = PickElements(selection, new HostNonReinforcedSelectionFilter(),
            "Выберите один или несколько 'пустых' хостов без арматуры");
        List<Element> targets = [.. targetIds.Select(id => doc.GetElement(id)).Where(e => e != null)];
        return (source, targets);
    }

    /// <summary>
    ///     Выбирает армированный хост, затем любые хосты (два шага).
    /// </summary>
    public static (Element Source, List<Element> Targets) PickHostReinforcedThenHosts(Document doc, Selection selection)
    {
        ElementId sourceId = PickElement(selection, new HostReinforcedSelectionFilter(),
            "Выберите один хост с размещенной внутри хоста арматурой категорий 'Несущая арматура' и(или) 'Армирование по площади'");
        Element source = doc.GetElement(sourceId)!;
        List<ElementId> targetIds = PickHosts(selection);
        List<Element> targets = [.. targetIds.Select(id => doc.GetElement(id)).Where(e => e != null)];
        return (source, targets);
    }

    /// <summary>
    ///     Выбирает армированные хосты, затем один неармированный (два шага).
    /// </summary>
    public static (List<Element> Sources, Element Target) PickHostsReinforcedThenHostNonReinforced(Document doc, Selection selection)
    {
        List<ElementId> sourceIds = PickHostsReinforced(selection);
        List<Element> sources = [.. sourceIds.Select(id => doc.GetElement(id)).Where(e => e != null)];
        ElementId targetId = PickElement(selection, new HostNonReinforcedSelectionFilter(), "Выберите один хост без арматуры");
        Element target = doc.GetElement(targetId)!;
        return (sources, target);
    }

    /// <summary>
    ///     Выбирает армированный хост, затем один неармированный (два шага).
    /// </summary>
    public static (Element Source, Element Target) PickHostReinforcedThenHostNonReinforced(Document doc, Selection selection)
    {
        ElementId sourceId = PickElement(selection, new HostReinforcedSelectionFilter(),
            "Выберите один хост с размещенной внутри хоста арматурой категорий 'Несущая арматура' и(или) 'Армирование по площади'");
        Element source = doc.GetElement(sourceId)!;
        ElementId targetId = PickElement(selection, new HostNonReinforcedSelectionFilter(), "Выберите один хост без арматуры");
        Element target = doc.GetElement(targetId)!;
        return (source, target);
    }

    /// <summary>
    ///     Выбирает арматурные стержни.
    /// </summary>
    public static List<Element> PickRebars(Document doc, Selection selection)
    {
        List<ElementId> ids = PickElements(selection, new RebarSelectionFilter(), "Выберите отдельные арматурные стержни");
        return [.. ids.Select(id => doc.GetElement(id)).Where(e => e != null)];
    }

    /// <summary>
    ///     Выбирает стену, затем плиту (два шага).
    /// </summary>
    public static (Element Wall, Element Floor) PickWallThenSlab(Document doc, Selection selection)
    {
        ElementId wallId = PickElement(selection, new WallSelectionFilter(), "Выберите стену");
        Element wall = doc.GetElement(wallId)!;
        ElementId floorId = PickElement(selection, new FloorSelectionFilter(), "Выберите плиту");
        Element floor = doc.GetElement(floorId)!;
        return (wall, floor);
    }

    #endregion
}
