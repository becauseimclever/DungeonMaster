using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace DungeonMaster.Web.Components.Auth;

/// <summary>
/// Displays login or logout controls based on the current authentication state.
/// </summary>
public partial class LoginDisplay
{
    [Inject]
    public AuthenticationStateProvider? AuthenticationStateProvider { get; set; }

    private ClaimsPrincipal? User { get; set; }

    private bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    private string? UserName => User?.Identity?.Name;

    protected override async Task OnInitializedAsync()
    {
        if (AuthenticationStateProvider is null)
        {
            return;
        }

        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        User = authState.User;
    }
}
