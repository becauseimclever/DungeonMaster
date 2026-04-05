namespace DungeonMaster.Web.Layout;

/// <summary>
/// Main application layout — composes TitleBar, NavMenu, content area, and RightPanel.
/// </summary>
public partial class MainLayout
{
    private bool _rightPanelVisible = false;

    /// <summary>Shows the right panel.</summary>
    public void ShowRightPanel()
    {
        _rightPanelVisible = true;
        _ = InvokeAsync(StateHasChanged);
    }

    /// <summary>Hides the right panel.</summary>
    public void HideRightPanel()
    {
        _rightPanelVisible = false;
        _ = InvokeAsync(StateHasChanged);
    }
}
