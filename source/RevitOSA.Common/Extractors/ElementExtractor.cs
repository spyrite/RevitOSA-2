using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitOSA.Common.Filters.ElementFilters;

namespace RevitOSA.Common.Extractors;

/// <summary>
///     Базовый класс-лист для извлечения элементов по материалу/фильтру.
///     Зависит только от Revit API и StructureElementFilters.
/// </summary>
public abstract class ElementExtractor(Document doc)
{
    protected readonly Document Doc = doc;
    protected readonly List<Element> Elems = [];
    protected readonly List<ElementId> ElemIds = [];
    protected FilteredElementCollector? Collector;
    protected ElementFilter DefaultFilter = StructureElementFilters.Union;

    protected void CollectAll()
    {
        Collector = new FilteredElementCollector(Doc)
            .WherePasses(DefaultFilter).WhereElementIsNotElementType();
        foreach (Element elem in Collector) CheckAndAdd(elem);
    }

    protected void CollectInView(ElementId viewId)
    {
        Collector = new FilteredElementCollector(Doc, viewId)
            .WherePasses(DefaultFilter).WhereElementIsNotElementType();
        foreach (Element elem in Collector) CheckAndAdd(elem);
    }

    protected void CollectByIds(ICollection<ElementId> ids)
    {
        Collector = new FilteredElementCollector(Doc, ids)
            .WherePasses(DefaultFilter).WhereElementIsNotElementType();
        foreach (Element elem in Collector) CheckAndAdd(elem);
    }

    protected abstract void CheckAndAdd(Element elem);

    /// <summary>
    ///     Список имён материалов элемента. Лист: только Revit API.
    /// </summary>
    public static List<string> GetMaterialNames(Element elem)
    {
        Document doc = elem.Document;
        List<string> materialNames = [];
        if (elem is HostObject)
        {
            if (doc.GetElement(elem.GetTypeId()) is HostObjAttributes elemType
                && ((elemType is WallType wallType && wallType.Kind != WallKind.Curtain)
                    || elemType is FloorType))
            {
                CompoundStructure cs = elemType.GetCompoundStructure();
                foreach (CompoundStructureLayer layer in cs.GetLayers())
                {
                    if (doc.GetElement(layer.MaterialId) is Material material)
                        materialNames.Add(material.Name);
                }
            }
        }
        else if (elem is FamilyInstance fi)
        {
            Parameter? materialParameter3 = null;
            if (fi.Symbol.GetParameters("1П_Материал").Count > 0)
                materialParameter3 = fi.Symbol.GetParameters("1П_Материал")[0];
            if (materialParameter3 == null && fi.Symbol.GetParameters("Материал").Count > 0)
                materialParameter3 = fi.Symbol.GetParameters("Материал")[0];

            Parameter? materialParameter4 = null;
            if (elem.GetParameters("1П_Материал").Count > 0)
                materialParameter4 = elem.GetParameters("1П_Материал")[0];
            if (materialParameter4 == null && elem.GetParameters("Материал").Count > 0)
                materialParameter4 = elem.GetParameters("Материал")[0];

            List<Parameter?> materialParameters =
            [
                fi.Symbol.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM),
                fi.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM),
                materialParameter3,
                materialParameter4
            ];
            foreach (Parameter? materialParameter in materialParameters)
            {
                if (materialParameter != null
                    && materialParameter.AsElementId() != ElementId.InvalidElementId)
                {
                    if (doc.GetElement(materialParameter.AsElementId()) is Material material)
                    {
                        materialNames.Add(material.Name);
                        break;
                    }
                }
            }
        }
        return materialNames;
    }

    public List<Element> ToElements() => Elems;
    public List<ElementId> ToElementIds() => ElemIds;
}
