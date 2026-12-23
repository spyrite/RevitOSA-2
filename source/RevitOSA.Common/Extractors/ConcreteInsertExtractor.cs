using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitOSA.Common.Extensions;

namespace RevitOSA.Common.Extractors;

/// <summary>
///     Извлекает закладные детали (FamilyInstance категорий GenericModel/StructConnections
///     с именем семейства, начинающимся на "220_" или "261_Монтажная петля").
///     Лист: зависит только от Revit API.
/// </summary>
public class ConcreteInsertExtractor(Document doc) : ElementExtractor(doc)
{
    /// <summary>
    ///     Фильтр экземпляров семейств категорий GenericModel и StructConnections.
    /// </summary>
    private static readonly ElementFilter InstanceFilter = new LogicalOrFilter(
        new LogicalAndFilter(
            new ElementClassFilter(typeof(FamilyInstance)),
            new ElementCategoryFilter(BuiltInCategory.OST_GenericModel)),
        new LogicalAndFilter(
            new ElementClassFilter(typeof(FamilyInstance)),
            new ElementCategoryFilter(BuiltInCategory.OST_StructConnections)));

    /// <summary>
    ///     Конструктор по виду.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="viewId">Id вида.</param>
    public ConcreteInsertExtractor(Document doc, ElementId viewId) : this(doc)
    {
        Collector = new FilteredElementCollector(doc, viewId).WherePasses(InstanceFilter);
        foreach (Element elem in Collector) CheckAndAdd(elem);
    }

    /// <summary>
    ///     Конструктор по сборке.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="ai">Сборка (AssemblyInstance).</param>
    public ConcreteInsertExtractor(Document doc, AssemblyInstance ai) : this(doc)
    {
        Collector = new FilteredElementCollector(doc, ai.GetMemberIds()).WherePasses(InstanceFilter);
        foreach (Element elem in Collector) CheckAndAdd(elem);
    }

    /// <summary>
    ///     Конструктор по хосту (ЗД, чей Host = заданный элемент).
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="host">Элемент-хост.</param>
    public ConcreteInsertExtractor(Document doc, Element host) : this(doc)
    {
        Collector = new FilteredElementCollector(doc).WherePasses(InstanceFilter);
        foreach (Element elem in Collector)
        {
            if (elem is FamilyInstance fi && fi.Host?.Id == host.Id)
                CheckAndAdd(elem);
        }
    }

    /// <summary>
    ///     Проверяет, является ли элемент закладной деталью, и добавляет в коллекцию.
    /// </summary>
    /// <param name="elem">Элемент Revit.</param>
    protected override void CheckAndAdd(Element elem)
    {
        if (!elem.IsConcreteInsert()) return;
        Elems.Add(elem);
        ElemIds.Add(elem.Id);
    }

    /// <summary>
    ///     Возвращает список закладных деталей.
    /// </summary>
    /// <returns>Список FamilyInstance-закладных деталей.</returns>
    public new List<FamilyInstance> ToElements() => [.. Elems.Cast<FamilyInstance>()];
}