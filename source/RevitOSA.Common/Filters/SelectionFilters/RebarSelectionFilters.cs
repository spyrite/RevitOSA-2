using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;

namespace RevitOSA.Common.Filters.SelectionFilters;

/// <summary>Разрешает выбор отдельных арматурных стержней.</summary>
public sealed class RebarSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => elem is Rebar;
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор арматурных стержней, стержней в системах и контейнеров.</summary>
public sealed class RebarOrContainerSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => elem is Rebar or RebarInSystem or RebarContainer;
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор только арматурных контейнеров.</summary>
public sealed class RebarContainerSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => elem is RebarContainer;
    public bool AllowReference(Reference reference, XYZ position) => false;
}
