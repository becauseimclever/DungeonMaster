using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace DungeonMaster.Web.Components.Layout;

/// <summary>
/// Dropdown for selecting the active UI theme.
/// </summary>
public partial class ThemeSelector
{
    private const string DefaultTheme = "dark";
    private const string ThemeStorageKey = "dm-theme";

    [Inject]
    public IJSRuntime? JsRuntime { get; set; }

    [Parameter]
    public string SelectedTheme { get; set; } = DefaultTheme;

    [Parameter]
    public EventCallback<string> OnThemeChanged { get; set; }

    private async Task OnChange(ChangeEventArgs e)
    {
        SelectedTheme = e.Value?.ToString() ?? DefaultTheme;
        if (JsRuntime is IJSInProcessRuntime)
        {
            try
            {
                await JsRuntime.InvokeVoidAsync("localStorage.setItem", ThemeStorageKey, SelectedTheme);
            }
            catch (Exception)
            {
                // Ignore JS interop failures in non-browser/test environments.
            }
        }

        await OnThemeChanged.InvokeAsync(SelectedTheme);
    }
}
