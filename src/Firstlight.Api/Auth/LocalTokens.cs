using Firstlight.Modules.Teams.Contracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Firstlight.Api.Auth;

internal static class LocalTokens
{
    public const string Issuer = "firstlight-local";
    public const string Audience = "firstlight-api";

    private const string SigningKeys = $"Authentication:Schemes:{JwtBearerDefaults.AuthenticationScheme}:SigningKeys";
    private const int MinimumKeyBytes = 32;

    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(8);

    public static string Create(IConfiguration configuration, string subject, string team)
    {
        var now = DateTime.UtcNow;
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now + Lifetime,
            Claims = new Dictionary<string, object>
            {
                [FirstlightClaims.Subject] = subject,
                [FirstlightClaims.Team] = team,
            },
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Key(configuration)), SecurityAlgorithms.HmacSha256),
        });
    }

    private static byte[] Key(IConfiguration configuration)
    {
        var value = configuration.GetSection(SigningKeys).GetChildren()
            .FirstOrDefault(key => key["Issuer"] == Issuer)?["Value"];
        var buffer = new byte[value?.Length ?? 0];
        return Convert.TryFromBase64String(value ?? "", buffer, out var length) && length >= MinimumKeyBytes
            ? buffer[..length]
            : throw new InvalidOperationException(
                $"The local signing key must be base64 text for at least {MinimumKeyBytes} random bytes.");
    }
}
