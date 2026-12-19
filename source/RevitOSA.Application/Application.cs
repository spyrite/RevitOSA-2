using Nice3point.Revit.Toolkit.External;
using RevitOSA.Application.Commands;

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
        var panel = Application.CreatePanel("Commands", "RevitOSA.Application");

        panel.AddPushButton<StartupCommand>("Execute")
            .SetImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon16.png")
            .SetLargeImage("/RevitOSA.Application;component/Resources/Icons/RibbonIcon32.png");
    }
}
