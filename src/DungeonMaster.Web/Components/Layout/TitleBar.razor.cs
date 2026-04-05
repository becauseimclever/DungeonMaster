using Microsoft.AspNetCore.Components;

namespace DungeonMaster.Web.Components.Layout;

/// <summary>
/// Fixed top title bar with branding on the left and action slots on the right.
/// </summary>
public partial class TitleBar
{
    /// <summary>Gets or sets the login / user display content slot (right side).</summary>
    [Parameter]
    public RenderFragment? LoginDisplay { get; set; }

    /// <summary>Gets or sets the theme selector content slot (right side).</summary>
    [Parameter]
    public RenderFragment? ThemeSelectorContent { get; set; }
}
