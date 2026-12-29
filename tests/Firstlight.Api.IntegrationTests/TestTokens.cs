using System.Security.Cryptography;
using Firstlight.Api.Auth;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Firstlight.Api.IntegrationTests;

public sealed record TokenOptions
{
    public string Issuer { get; init; } = LocalTokens.Issuer;

    public string Audience { get; init; } = LocalTokens.Audience;

    public string Algorithm { get; init; } = SecurityAlgorithms.HmacSha256;

    public string Key { get; init; } = PostgresFixture.SigningKey;

    public TimeSpan ExpiresIn { get; init; } = TimeSpan.FromMinutes(30);
}

internal static class TestTokens
{
    public static string NewKey() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public static string Create(string subject, string? team, TokenOptions? options = null)
    {
        options ??= new TokenOptions();
        var now = DateTime.UtcNow;
        var claims = new Dictionary<string, object> { ["sub"] = subject };
        if (team is not null)
        {
            claims["team"] = team;
        }

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = options.Issuer,
            Audience = options.Audience,
            IssuedAt = now.AddHours(-1),
            NotBefore = now.AddHours(-1),
            Expires = now + options.ExpiresIn,
            Claims = claims,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Convert.FromBase64String(options.Key)), options.Algorithm),
        });
    }
}
