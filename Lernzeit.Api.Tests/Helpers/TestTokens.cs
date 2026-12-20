using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Lernzeit.Api.Tests.Helpers;

public static class TestTokens
{
    public const string TenantId = "11111111-1111-1111-1111-111111111111";
    public const string ClientId = "22222222-2222-2222-2222-222222222222";
    public const string UserId = "33333333-3333-3333-3333-333333333333";
    
    public static readonly SymmetricSecurityKey SigningKey = new (Encoding.UTF8.GetBytes("lernzeit-test-signing-key-only-for-automated-tests"));
    
    public static string Issuer(string tenantId = TenantId) => $"https://login.microsoftonline.com/{tenantId}/v2.0";

    public static string Create(
        string email,
        string tenantId = TenantId,
        string audience = ClientId,
        DateTime? expires = null,
        string? userId = UserId)
    {
        var expiresAt = expires ?? DateTime.UtcNow.AddHours(1);
        var claims = new Dictionary<string, object>
        {
            ["tid"] = tenantId,
            ["preferred_username"] = email,
            ["name"] = "Test User",
            ["ver"] = "2.0"
        };
        if (userId is not null)
        {
            claims["oid"] = userId;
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