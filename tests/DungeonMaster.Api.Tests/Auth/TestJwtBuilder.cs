using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using Microsoft.IdentityModel.Tokens;

namespace DungeonMaster.Api.Tests.Auth;

/// <summary>Helper that mints test JWTs signed with the factory's test key.</summary>
internal static class TestJwtBuilder
{
    public static string CreateToken(
        string[] roles,
        DateTime? expires = null,
        SigningCredentials? signingCredentials = null)
    {
        var claims = roles
            .Select(r => new Claim(ClaimTypes.Role, r))
            .Append(new Claim(ClaimTypes.NameIdentifier, "test-user"))
            .ToList();

        var tokenExpires = expires ?? DateTime.UtcNow.AddHours(1);
        var notBefore = tokenExpires <= DateTime.UtcNow
            ? tokenExpires.AddMinutes(-1)
            : DateTime.UtcNow.AddMinutes(-1);

        var handler = new JwtSecurityTokenHandler();
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            NotBefore = notBefore,
            IssuedAt = notBefore,
            Expires = tokenExpires,
            SigningCredentials = signingCredentials
                ?? new SigningCredentials(
                    JwtAuthWebApplicationFactory.TestSigningKey,
                    SecurityAlgorithms.HmacSha256),
        };

        return handler.WriteToken(handler.CreateToken(descriptor));
    }
}
