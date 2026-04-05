using Bunit;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Bunit.TestDoubles;

/// <summary>
/// Test authorization helpers for bUnit contexts.
/// </summary>
public static class TestAuthorizationExtensions
{
    /// <summary>
    /// Registers a test authentication state provider and returns a context for configuring users.
    /// </summary>
    public static TestAuthorizationContext AddTestAuthorization(this BunitContext context)
    {
        context.AddAuthorization();
        var provider = new TestAuthenticationStateProvider();
        context.Services.AddScoped<AuthenticationStateProvider>(_ => provider);

        return new TestAuthorizationContext(provider);
    }
}
