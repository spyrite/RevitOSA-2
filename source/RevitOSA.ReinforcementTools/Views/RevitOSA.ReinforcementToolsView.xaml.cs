using RevitOSA.ReinforcementTools.ViewModels;

namespace RevitOSA.ReinforcementTools.Views;

/// <summary>
///     Represents the add-in window.
/// </summary>
public sealed partial class RevitOSA_ReinforcementToolsView
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="RevitOSA_ReinforcementToolsView" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that the window binds to.</param>
    public RevitOSA_ReinforcementToolsView(RevitOSA_ReinforcementToolsViewModel viewModel)
    {
        DataContext = viewModel;
        InitializeComponent();
    }
}
