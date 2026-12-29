using Firstlight.Modules.Teams.Application;
using Firstlight.Modules.Teams.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Firstlight.Modules.Teams.Api;

internal sealed class MembershipRequirement : IAuthorizationRequirement;

internal static class MembershipAuthorization
{
    public static void AddMembershipAuthorization(this IServiceCollection services)
    {
        var members = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new MembershipRequirement())
            .Build();

        services.AddScoped<IAuthorizationHandler, MembershipHandler>();
        services.AddAuthorizationBuilder().SetDefaultPolicy(members).SetFallbackPolicy(members);
    }
}

internal sealed class MembershipHandler(IMemberDirectory directory, CurrentMember current, ILogger<MembershipHandler> logger)
    : AuthorizationHandler<MembershipRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MembershipRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var subject = context.User.FindFirst(FirstlightClaims.Subject)?.Value;
        var team = context.User.FindFirst(FirstlightClaims.Team)?.Value;
        if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(team))
        {
            logger.LogWarning("Access denied: the token names no user or no team.");
            context.Fail();
            return;
        }

        var cancellationToken = (context.Resource as HttpContext)?.RequestAborted ?? CancellationToken.None;
        if (await directory.FindAsync(subject, team, cancellationToken) is not { } member)
        {
            logger.LogWarning("Access denied: the user is not a member of the team in the token.");
            context.Fail();
            return;
        }

        current.Set(member);
        context.Succeed(requirement);
    }
}
