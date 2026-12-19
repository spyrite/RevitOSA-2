using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI.Selection;
using Nice3point.Revit.Toolkit.External;

namespace RevitOSA.SelectionTools.Commands;

[Transaction(TransactionMode.ReadOnly)]
public class SelectTagsOfSelected : ExternalCommand
{
    public override void Execute()
    {
        Document doc = Application.ActiveUIDocument.Document;
        View view = Application.ActiveUIDocument.ActiveView;
        Selection selection = Application.ActiveUIDocument.Selection;

        ICollection<ElementId> selectedElementIds = selection.GetElementIds();

        List<ElementId> tagIds = [.. new FilteredElementCollector(doc, view.Id)
            .OfClass(typeof(IndependentTag))
            .Cast<IndependentTag>()
            .Where(tag => selectedElementIds.Intersect(tag.GetTaggedLocalElementIds()).Any())
            .Select(tag => tag.Id)];

        List<ElementId> allIds = [.. selectedElementIds, .. tagIds];
        selection.SetElementIds(allIds);
    }
}
