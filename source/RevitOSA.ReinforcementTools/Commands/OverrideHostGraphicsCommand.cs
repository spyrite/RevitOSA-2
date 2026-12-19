using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;
using RevitOSA.Common.Filters.ElementFilters;
using RevitOSA.Common.Tools;

namespace RevitOSA.ReinforcementTools.Commands;

/// <summary>
///     Подсвечивает армированные хосты на текущем виде сплошной зелёной заливкой.
///     Вспомогательный инструмент: помогает визуально определить, что заармировано, а что нет.
///     Работает только с активным видом (не требует выделения).
/// </summary>
[Transaction(TransactionMode.Manual)]
public class OverrideHostGraphicsCommand : ExternalCommand
{
    public override void Execute()
    {
        Document doc = Application.ActiveUIDocument.Document;
        View view = Application.ActiveUIDocument.ActiveView;

        List<ElementId> hostIds = [.. new FilteredElementCollector(doc, view.Id)
            .WherePasses(StructureElementFilters.Union)
            .WhereElementIsNotElementType()
            .Where(elem => RebarHostTools.IsHostIsReinforced(elem))
            .Select(elem => elem.Id)];

        if (hostIds.Count == 0) return;

        OverrideGraphicSettings ogs = GetOverrideSettings(doc);

        using Transaction tx = new(doc);
        tx.Start("Подсветка армированных хостов");
        foreach (ElementId id in hostIds) view.SetElementOverrides(id, ogs);
        tx.Commit();
    }

    private static OverrideGraphicSettings GetOverrideSettings(Document doc)
    {
        OverrideGraphicSettings ogs = new();
        ElementId? solidPatternId = new FilteredElementCollector(doc)
            .OfClass(typeof(FillPatternElement))
            .Cast<FillPatternElement>()
            .Where(fp => fp.GetFillPattern().Name == "<Сплошная заливка>")
            .Select(fp => fp.Id)
            .FirstOrDefault();

        if (solidPatternId != null)
        {
            ogs.SetSurfaceForegroundPatternVisible(true);
            ogs.SetSurfaceForegroundPatternId(solidPatternId);
            ogs.SetSurfaceForegroundPatternColor(new Color(128, 255, 0));
        }
        return ogs;
    }
}
