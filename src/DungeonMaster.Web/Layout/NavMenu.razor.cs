using Microsoft.AspNetCore.Components;

namespace DungeonMaster.Web.Layout;

/// <summary>
/// Left navigation menu with collapse/expand toggle.
/// </summary>
public partial class NavMenu
{
    [Parameter]
    public bool IsCollapsed { get; set; } = false;

    private string NavCssClass => IsCollapsed
        ? "dm-nav dm-nav--collapsed"
        : "dm-nav";

    public void ToggleCollapse()
    {
        IsCollapsed = !IsCollapsed;
        _ = InvokeAsync(StateHasChanged);
    }
}
