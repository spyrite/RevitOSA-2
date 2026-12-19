using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;
using RevitOSA.Common.Filters.ElementFilters;

namespace RevitOSA.SelectionTools.Commands;

[Transaction(TransactionMode.ReadOnly)]
public class SelectMirroredDoors : ExternalCommand
{
    public override void Execute()
    {
        UIDocument uiDoc = Application.ActiveUIDocument;
        Document doc = uiDoc.Document;
        View view = uiDoc.ActiveView;

        List<ElementId> mirroredDoorIds = [.. new FilteredElementCollector(doc, view.Id)
            .WherePasses(VoidFilters.Doors)
            .Cast<FamilyInstance>()
            .Where(window => window.Mirrored)
            .Select(window => window.Id)];

        uiDoc.Selection.SetElementIds(mirroredDoorIds);
    }
}
