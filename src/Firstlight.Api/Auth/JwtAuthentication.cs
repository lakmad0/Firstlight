using Firstlight.Modules.Teams.Contracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Firstlight.Api.Auth;

internal static class JwtAuthentication
{
    private static readonly TimeSpan AllowedClockDifference = TimeSpan.FromSeconds(30);

    public static void AddJwtAuthentication(this WebApplicationBuilder builder)
    {
        var isDevelopment = builder.Environment.IsDevelopment();

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters.NameClaimType = FirstlightClaims.Subject;
            options.TokenValidationParameters.ClockSkew = AllowedClockDifference;
            options.TokenValidationParameters.ValidAlgorithms =
                [isDevelopment ? SecurityAlgorithms.HmacSha256 : SecurityAlgorithms.RsaSha256];
        });

        builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Validate(
                options => isDevelopment || !string.IsNullOrWhiteSpace(options.Authority),
                "Set 'Authentication:Schemes:Bearer:Authority' to the login server. Local tokens are accepted only in Development.")
            .ValidateOnStart();
    }
}
