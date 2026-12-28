using Firstlight.Modules.Knowledge;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Firstlight.Api.IntegrationTests;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("pgvector/pgvector:1.0.0-pg18").Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        await using var app = CreateApp();
        await app.Services.MigrateKnowledgeAsync();
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    public WebApplicationFactory<Program> CreateApp() => CreateApp(_container.GetConnectionString());

    public static WebApplicationFactory<Program> CreateApp(string connectionString) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
            host.UseSetting("ConnectionStrings:Firstlight", connectionString));
}
