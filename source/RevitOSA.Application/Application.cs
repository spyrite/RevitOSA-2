using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;
using RevitOSA.Application.Commands;
using RevitOSA.ReinforcementTools.Commands;
using RevitOSA.SelectionTools.Commands;

namespace RevitOSA.Application;

/// <summary>
///     Provides the Revit application entry point.
/// </summary>
[UsedImplicitly]
public class Application : AsyncExternalApplication
{
    /// <inheritdoc />
    public override async Task OnStartupAsync()
    {
        await Host.StartAsync();
        CreateRibbon();
    }

    /// <inheritdoc />
    public override async Task OnShutdownAsync()
    {
        await Host.StopAsync();
    }

    private void CreateRibbon()
    {
        // Панель выбора
        RibbonPanel selectionPanel = Application.CreatePanel("Выбор", "RevitOSA.SelectionTools");
        selectionPanel.AddPushButton<SelectMirroredWindows>("Зеркальные окна")
            .SetImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon16.png")
            .SetLargeImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon32.png");
        selectionPanel.AddPushButton<SelectMirroredDoors>("Зеркальные двери")
            .SetImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon16.png")
            .SetLargeImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon32.png");
        selectionPanel.AddPushButton<SelectTagsOfSelected>("Марки выбора")
            .SetImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon16.png")
            .SetLargeImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon32.png");

        // Панель армирования
        RibbonPanel reinforcementPanel = Application.CreatePanel("Армирование", "RevitOSA.ReinforcementTools");
        reinforcementPanel.AddPushButton<RebarCoversToZeroCommand>("Обнулить ЗС")
            .SetImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon16.png")
            .SetLargeImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon32.png");
        reinforcementPanel.AddPushButton<OverrideHostGraphicsCommand>("Подсветить хосты")
            .SetImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon16.png")
            .SetLargeImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon32.png");
    }
}
