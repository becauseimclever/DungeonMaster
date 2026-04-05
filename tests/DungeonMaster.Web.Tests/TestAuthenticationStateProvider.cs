using System.Security.Claims;

using Microsoft.AspNetCore.Components.Authorization;

namespace Bunit.TestDoubles;

/// <summary>
/// Authentication state provider for unit tests.
/// </summary>
internal sealed class TestAuthenticationStateProvider : AuthenticationStateProvider
{
    private ClaimsPrincipal _currentUser = new ClaimsPrincipal(new ClaimsIdentity());

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
        => Task.FromResult(new AuthenticationState(_currentUser));

    public void SetUser(string? userName, IEnumerable<string> roles)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
        }
        else
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, userName) };
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
            _currentUser = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
        }

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
