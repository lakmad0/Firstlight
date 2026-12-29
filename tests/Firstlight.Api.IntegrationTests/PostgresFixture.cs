using System.Security.Cryptography;
using System.Text;
using Firstlight.Api.Auth;
using Firstlight.Modules.Knowledge;
using Firstlight.Modules.Teams;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Firstlight.Api.IntegrationTests;

public sealed class PostgresFixture : IAsyncLifetime
{
    private const string LoginScript = "/create-api-login.sql";
    private static readonly string ApiPassword = $"it's {RandomNumberGenerator.GetHexString(32)}";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("pgvector/pgvector:1.0.0-pg18")
        .WithEnvironment("API_DB_PASSWORD", ApiPassword)
        .Build();

    public static string SigningKey { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

    public string OwnerConnectionString => _container.GetConnectionString();

    public string ApiConnectionString =>
        new NpgsqlConnectionStringBuilder(OwnerConnectionString) { Username = "firstlight_api", Password = ApiPassword }.ConnectionString;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        await using var app = CreateApp();
        await app.Services.MigrateTeamsAsync();
        await app.Services.MigrateKnowledgeAsync();
        await CreateApiLoginAsync();
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    public WebApplicationFactory<Program> CreateApp() => CreateApp(OwnerConnectionString);

    public WebApplicationFactory<Program> CreateLimitedApp() => CreateApp(ApiConnectionString);

    public static WebApplicationFactory<Program> CreateApp(string connectionString, string environment = "Development") =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(host => host
            .UseEnvironment(environment)
            .UseSetting("ConnectionStrings:Firstlight", connectionString)
            .UseSetting("Authentication:Schemes:Bearer:SigningKeys:0:Issuer", LocalTokens.Issuer)
            .UseSetting("Authentication:Schemes:Bearer:SigningKeys:0:Value", SigningKey));

    public async Task CreateApiLoginAsync()
    {
        var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "create-api-login.sql"));
        await _container.CopyAsync(Encoding.UTF8.GetBytes(script), LoginScript);
        var result = await _container.ExecAsync(["psql", "--username=postgres", "--no-psqlrc", $"--file={LoginScript}"]);
        Assert.True(result.ExitCode == 0, result.Stderr);
    }
}
