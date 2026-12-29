using Firstlight.Modules.Teams.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Firstlight.Modules.Teams.Api;

public static class TeamsEndpoints
{
    public static void MapTeamsEndpoints(this IEndpointRouteBuilder app) =>
        app.MapGet("/me", (CurrentMember current) => TypedResults.Ok(current.Value));
}
