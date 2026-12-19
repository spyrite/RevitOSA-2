using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using RevitOSA.Common.Filters.ElementFilters;
using RevitOSA.Common.Tools;

namespace RevitOSA.Common.Filters.SelectionFilters;

/// <summary>Разрешает выбор конструктивных элементов и произвольных форм (хостов).</summary>
public sealed class HostSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        ElementFilter filter = new LogicalOrFilter(StructureElementFilters.Union, new ElementClassFilter(typeof(DirectShape)));
        return filter.PassesFilter(elem);
    }
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор хостов с размещённой внутри арматурой.</summary>
public sealed class HostReinforcedSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => RebarHostTools.IsHostIsReinforced(elem);
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор конструктивных хостов без арматуры.</summary>
public sealed class HostNonReinforcedSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
        => StructureElementFilters.Union.PassesFilter(elem) && !RebarHostTools.IsHostIsReinforced(elem);
    public bool AllowReference(Reference reference, XYZ position) => false;
}
