namespace Bunit.TestDoubles;

/// <summary>
/// Provides test helpers for configuring authentication state.
/// </summary>
public sealed class TestAuthorizationContext
{
    private readonly TestAuthenticationStateProvider _provider;
    private string? _userName;
    private List<string> _roles = new();

    internal TestAuthorizationContext(TestAuthenticationStateProvider provider)
    {
        _provider = provider;
    }

    /// <summary>Marks the user as authorized.</summary>
    public void SetAuthorized(string userName = "Test user")
    {
        _userName = userName;
        UpdateUser();
    }

    /// <summary>Assigns roles to the authorized user.</summary>
    public void SetRoles(params string[] roles)
    {
        _roles = roles.ToList();
        UpdateUser();
    }

    /// <summary>Marks the user as not authorized.</summary>
    public void SetNotAuthorized()
    {
        _userName = null;
        _roles.Clear();
        UpdateUser();
    }

    private void UpdateUser()
    {
        _provider.SetUser(_userName, _roles);
    }
}
