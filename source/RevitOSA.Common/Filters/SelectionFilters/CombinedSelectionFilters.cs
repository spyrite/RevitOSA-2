using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;
using RevitOSA.Common.Extensions;

namespace RevitOSA.Common.Filters.SelectionFilters;

/// <summary>Разрешает выбор хостов с единственным контейнером либо самих контейнеров.</summary>
public sealed class HRCCombinedSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
        => elem.IsReinforcedWithOneRCOnly() || elem is RebarContainer;
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор армированных хостов, сборок из стержней либо отдельных стержней.</summary>
public sealed class HAIRCombinedSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
        => elem.IsReinforced()
           || (elem is AssemblyInstance ai && ai.ConsistsOfRebarOnly())
           || elem is Rebar;
    public bool AllowReference(Reference reference, XYZ position) => false;
}
