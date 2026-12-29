using Firstlight.Modules.Knowledge.Application;
using Firstlight.Modules.Knowledge.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Firstlight.Modules.Knowledge;

public static class KnowledgeModule
{
    public static IServiceCollection AddKnowledgeModule(this IServiceCollection services, string connectionStringName)
    {
        services.AddDbContext<KnowledgeDbContext>((provider, options) => options
            .UseNpgsql(
                provider.GetRequiredService<IConfiguration>().GetConnectionString(connectionStringName),
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", KnowledgeDbContext.Schema))
            .AddInterceptors(provider.GetRequiredService<TeamSession>())
            .ConfigureWarnings(warnings => warnings.Log((RelationalEventId.CommandError, LogLevel.Debug))));

        services.AddScoped<TeamSession>();
        services.AddScoped<ITeamDocuments, EfTeamDocuments>();
        services.AddScoped<IDocumentRepository, EfDocumentRepository>();
        services.AddSingleton<IDocumentSource, MarkdownDocumentSource>();
        services.AddScoped<DocumentImporter>();
        return services;
    }

    public static async Task MigrateKnowledgeAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>().Database.MigrateAsync(cancellationToken);
    }

    public static async Task<ImportResult> ImportDocumentsAsync(
        this IServiceProvider services, string folder, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<DocumentImporter>().ImportAsync(folder, cancellationToken);
    }
}
