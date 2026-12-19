using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitOSA.Common.Filters.ElementFilters;

namespace RevitOSA.Common.Extractors;

/// <summary>
///     Извлекает из набора только железобетонные элементы (материал начинается с "Бетон").
/// </summary>
public class ConcreteExtractor(Document doc) : ElementExtractor(doc)
{
    public ConcreteExtractor(Document doc, ElementId viewId) : this(doc) => CollectInView(viewId);
    public ConcreteExtractor(Document doc, ICollection<ElementId> elemSetIds) : this(doc) => CollectByIds(elemSetIds);
    public ConcreteExtractor(Document doc, AssemblyInstance ai) : this(doc) => CollectByIds(ai.GetMemberIds());

    protected override void CheckAndAdd(Element elem)
    {
        foreach (string materialName in GetMaterialNames(elem))
        {
            if (materialName.StartsWith("Бетон"))
            {
                Elems.Add(elem);
                ElemIds.Add(elem.Id);
                break;
            }
        }
    }

    public static bool IsConcrete(Element elem)
    {
        foreach (string materialName in GetMaterialNames(elem))
            if (materialName.StartsWith("Бетон")) return true;
        return false;
    }

    public List<ElementId> ToFloorIds() => [.. new FilteredElementCollector(Doc, ElemIds).WherePasses(StructureElementFilters.Floors).ToElementIds()];
    public List<ElementId> ToColumnIds() => [.. new FilteredElementCollector(Doc, ElemIds).WherePasses(StructureElementFilters.Columns).ToElementIds()];
    public List<ElementId> ToWallIds() => [.. new FilteredElementCollector(Doc, ElemIds).WherePasses(StructureElementFilters.Walls).ToElementIds()];
    public List<ElementId> ToBeamIds() => [.. new FilteredElementCollector(Doc, ElemIds).WherePasses(StructureElementFilters.Beams).ToElementIds()];
    public List<ElementId> ToStairIds() => [.. new FilteredElementCollector(Doc, ElemIds).WherePasses(StructureElementFilters.Stairs).ToElementIds()];
    public List<ElementId> ToFoundationIds() => [.. new FilteredElementCollector(Doc, ElemIds).WherePasses(StructureElementFilters.Foundations).ToElementIds()];
    public List<ElementId> ToGMIds() => [.. new FilteredElementCollector(Doc, ElemIds).WherePasses(StructureElementFilters.GMs).ToElementIds()];
}
