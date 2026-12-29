using System.Net.Http.Headers;
using Firstlight.Modules.Knowledge;
using Firstlight.Modules.Teams;
using Firstlight.Modules.Teams.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Firstlight.Api.IntegrationTests;

public sealed class TeamsFixture : IAsyncLifetime
{
    public PostgresFixture Postgres { get; } = new();

    public WebApplicationFactory<Program> App { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await Postgres.InitializeAsync();
        await using var owner = Postgres.CreateApp();
        Assert.True(await owner.Services.AddDemoTeamsAsync());
        await ImportAsync(owner.Services);
        App = Postgres.CreateLimitedApp();
    }

    public async Task DisposeAsync()
    {
        await App.DisposeAsync();
        await Postgres.DisposeAsync();
    }

    public HttpClient ClientFor(string subject, string? team) => ClientWith(TestTokens.Create(subject, team));

    public HttpClient ClientWith(string token)
    {
        var client = App.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task ExecuteAsOwnerAsync(string sql)
    {
        await using var owner = Postgres.CreateApp();
        await using var scope = owner.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<TeamsDbContext>().Database.ExecuteSqlRawAsync(sql);
    }

    private static async Task ImportAsync(IServiceProvider services)
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            Write(folder, "payments", "RB-PAY-001");
            Write(folder, "payments", "INC-PAY-001");
            Write(folder, "storefront", "RB-STO-001");
            await services.ImportDocumentsAsync(folder.FullName);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    private static void Write(DirectoryInfo folder, string team, string code) => File.WriteAllText(
        Path.Combine(folder.CreateSubdirectory(team).FullName, $"{code}.md"),
        $"---\ncode: {code}\nteam: {team}\nservice: api\ntitle: Title of {code}\ndate: 2026-05-12\n---\n\nBody of {code}\n");
}
