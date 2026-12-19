using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;
using RevitOSA.Common.Filters.ElementFilters;
using RevitOSA.Common.Tools;

namespace RevitOSA.SelectionTools.Filters;

/// <summary>
///     Разрешает выбор отдельных арматурных стержней.
/// </summary>
public sealed class RebarSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return elem is Rebar;
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор арматурных стержней, стержней в системах и контейнеров.
/// </summary>
public sealed class RebarOrContainerSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return elem is Rebar or RebarInSystem or RebarContainer;
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор только арматурных контейнеров.
/// </summary>
public sealed class RebarContainerSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return elem is RebarContainer;
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор хостов с размещённой внутри арматурой.
/// </summary>
public sealed class HostReinforcedSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return RebarHostTools.IsHostIsReinforced(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор конструктивных хостов без арматуры.
/// </summary>
public sealed class HostNonReinforcedSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return StructureElementFilters.Union.PassesFilter(elem)
            && !RebarHostTools.IsHostIsReinforced(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор хостов с единственным контейнером либо самих контейнеров.
/// </summary>
public sealed class HRCCombinedSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return RebarHostTools.IsHostIsReinforcedWithOneRCOnly(elem)
            || elem is RebarContainer;
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор армированных хостов, сборок из стержней либо отдельных стержней.
/// </summary>
public sealed class HAIRCombinedSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return RebarHostTools.IsHostIsReinforced(elem)
            || (elem is AssemblyInstance ai && AssemblyTools.IsAIConsistOfRebarOnly(ai))
            || elem is Rebar;
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}
