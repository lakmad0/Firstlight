using Firstlight.Modules.Teams.Api;
using Firstlight.Modules.Teams.Application;
using Firstlight.Modules.Teams.Contracts;
using Firstlight.Modules.Teams.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Firstlight.Modules.Teams;

public static class TeamsModule
{
    public static IServiceCollection AddTeamsModule(this IServiceCollection services, string connectionStringName)
    {
        services.AddDbContext<TeamsDbContext>((provider, options) => options
            .UseNpgsql(
                provider.GetRequiredService<IConfiguration>().GetConnectionString(connectionStringName),
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", TeamsDbContext.Schema))
            .ConfigureWarnings(warnings => warnings.Log((RelationalEventId.CommandError, LogLevel.Debug))));

        services.AddScoped<IMemberDirectory, EfMemberDirectory>();
        services.AddScoped<IDemoTeams, EfDemoTeams>();
        services.AddScoped<CurrentMember>();
        services.AddScoped<ICurrentMember>(provider => provider.GetRequiredService<CurrentMember>());
        services.AddMembershipAuthorization();
        return services;
    }

    public static async Task MigrateTeamsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<TeamsDbContext>().Database.MigrateAsync(cancellationToken);
    }

    public static async Task<bool> AddDemoTeamsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IDemoTeams>().AddAsync(cancellationToken);
    }
}
