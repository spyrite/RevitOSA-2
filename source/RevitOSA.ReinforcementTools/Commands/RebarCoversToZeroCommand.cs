using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using Nice3point.Revit.Toolkit.External;
using RevitOSA.Common.Assistants;
using RevitOSA.Common.Filters.ElementFilters;
using RevitOSA.Common.Services;
using RevitOSA.Common.Tools;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;

namespace RevitOSA.ReinforcementTools.Commands;

/// <summary>
///     Обнуляет защитный слой арматуры у выбранных хостов.
///     Если есть текущее выделение — фильтрует его по конструктивным элементам.
///     Если выделения нет — запрашивает хосты у пользователя.
/// </summary>
[Transaction(TransactionMode.Manual)]
public class RebarCoversToZeroCommand : ExternalCommand
{
    public override void Execute()
    {
        Document doc = Application.ActiveUIDocument.Document;
        Selection selection = Application.ActiveUIDocument.Selection;

        List<ElementId> elementIds = selection.GetElementIds().Count > 0
            ? ElementQueryService.FilterElementIds(doc, selection.GetElementIds(), StructureElementFilters.Union)
            : SelectionService.PickHosts(selection);

        if (elementIds.Count == 0) return;

        using Transaction tx = new(doc);
        FailureHandlingOptions failureOpt = tx.GetFailureHandlingOptions();
        failureOpt.SetForcedModalHandling(false);
        tx.SetFailureHandlingOptions(failureOpt);

        tx.Start("Обнуление защитного слоя для арматуры");

        foreach (ElementId id in elementIds)
        {
            Element? elem = doc.GetElement(id);
            if (elem != null) RebarCoverAssistant.RebarCoversToZero(elem);
        }

        tx.Commit();
    }
}
