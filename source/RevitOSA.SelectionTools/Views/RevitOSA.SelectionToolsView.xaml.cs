using RevitOSA.SelectionTools.ViewModels;

namespace RevitOSA.SelectionTools.Views;

/// <summary>
///     Represents the add-in window.
/// </summary>
public sealed partial class RevitOSA_SelectionToolsView
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="RevitOSA_SelectionToolsView" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that the window binds to.</param>
    public RevitOSA_SelectionToolsView(RevitOSA_SelectionToolsViewModel viewModel)
    {
        DataContext = viewModel;
        InitializeComponent();
    }
}
