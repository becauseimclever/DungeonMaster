using Microsoft.AspNetCore.Components;

namespace DungeonMaster.Web.Components.Layout;

/// <summary>
/// Slide-in right panel for contextual advanced configuration.
/// </summary>
public partial class RightPanel
{
    [Parameter]
    public bool IsVisible { get; set; } = false;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private string PanelCssClass => IsVisible
        ? "dm-right-panel"
        : "dm-right-panel dm-right-panel--hidden";

    private void Close()
    {
        IsVisible = false;
        StateHasChanged();
    }
}
