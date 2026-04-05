using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace DungeonMaster.Web.Components.Auth;

/// <summary>
/// Displays login or logout controls based on the current authentication state.
/// </summary>
public partial class LoginDisplay : IDisposable
{
    [Inject]
    private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private ClaimsPrincipal? User { get; set; }

    private bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    private string? UserName => User?.Identity?.Name;

    public void Dispose()
    {
        AuthenticationStateProvider.AuthenticationStateChanged -= OnAuthenticationStateChanged;
    }

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        User = authState.User;

        AuthenticationStateProvider.AuthenticationStateChanged += OnAuthenticationStateChanged;
    }

    private async void OnAuthenticationStateChanged(Task<AuthenticationState> task)
    {
        var authState = await task;
        User = authState.User;
        await InvokeAsync(StateHasChanged);
    }

    private void BeginLogin() =>
        Navigation.NavigateTo("authentication/login");

    private void BeginLogout(MouseEventArgs args) =>
        Navigation.NavigateToLogout("authentication/logout");
}
