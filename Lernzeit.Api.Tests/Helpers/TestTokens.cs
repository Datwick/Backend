using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Lernzeit.Api.Tests.Helpers;

/// <summary>
/// Creates signed tokens for tests that look like tokens from Microsoft Entra ID.
/// </summary>
public static class TestTokens
{
    public const string TenantId = "11111111-1111-1111-1111-111111111111";
    public const string ClientId = "22222222-2222-2222-2222-222222222222";
    public const string UserId = "33333333-3333-3333-3333-333333333333";
    
    public static readonly SymmetricSecurityKey SigningKey = new (Encoding.UTF8.GetBytes("lernzeit-test-signing-key-only-for-automated-tests"));
    
    /// <summary>
    /// Builds the issuer of a tenant the same way Microsoft Entra ID does.
    /// </summary>
    /// <param name="tenantId">The id of the tenant.</param>
    /// <returns>The issuer URL of the tenant.</returns>
    public static string Issuer(string tenantId = TenantId) => $"https://login.microsoftonline.com/{tenantId}/v2.0";

    /// <summary>
    /// Creates a signed token for the given e-mail address.
    /// </summary>
    /// <param name="email">The e-mail address. Its domain decides the role.</param>
    /// <param name="tenantId">The tenant that issued the token.</param>
    /// <param name="audience">The application the token is meant for.</param>
    /// <param name="expires">When the token expires. One hour from now if not set.</param>
    /// <param name="userId">The value of the oid claim, or null for a token without oid.</param>
    /// <param name="nonce">The nonce of the sign-in, or null for a token without nonce.</param>
    /// <param name="loginHint">The value of the login_hint claim, or null for a token without it.</param>
    /// <returns>The signed token.</returns>
    public static string Create(
        string email,
        string tenantId = TenantId,
        string audience = ClientId,
        DateTime? expires = null,
        string? userId = UserId,
        string? nonce = null,
        string? loginHint = null)
    {
        var expiresAt = expires ?? DateTime.UtcNow.AddHours(1);
        var claims = new Dictionary<string, object>
        {
            ["sub"] = "test-subject",
            ["tid"] = tenantId,
            ["preferred_username"] = email,
            ["name"] = "Test User",
            ["ver"] = "2.0"
        };
        if (userId is not null)
        {
            claims["oid"] = userId;
        }
        
        if(nonce is not null)
        {
            claims["nonce"] = nonce;
        }

        if (loginHint is not null)
        {
            claims["login_hint"] = loginHint;
        }

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer(tenantId),
            Audience = audience,
            IssuedAt = expiresAt.AddHours(-1),
            NotBefore = expiresAt.AddHours(-1),
            Expires = expiresAt,
            Claims = claims,
            SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256)
        });
    }
}