using Firstlight.Modules.Knowledge.Domain;
using Firstlight.Modules.Knowledge.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Firstlight.Api.IntegrationTests;

public sealed class ImportTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>, IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory();
    private readonly StringWriter _output = new();
    private readonly StringWriter _error = new();

    public void Dispose()
    {
        _folder.Delete(recursive: true);
        _output.Dispose();
        _error.Dispose();
    }

    [Fact]
    public async Task Should_KeepDatabaseInStepWithFolder_When_ImportedAgain()
    {
        await using var app = postgres.CreateApp();
        Write("RB-PAY-001", "First");
        Write("INC-PAY-001", "Second");
        Assert.Equal(0, await RunAsync(app.Services, "import-documents", _folder.FullName));

        Write("RB-PAY-001", "Changed");
        File.Delete(PathOf("INC-PAY-001"));
        Assert.Equal(0, await RunAsync(app.Services, "import-documents", _folder.FullName));

        Assert.EndsWith("Added 0, updated 1, removed 1, unchanged 0.", _output.ToString().TrimEnd());
        await using var scope = app.Services.CreateAsyncScope();
        var stored = await scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>().Documents.IgnoreQueryFilters().SingleAsync();
        Assert.Equal(("RB-PAY-001", DocumentKind.Runbook, "Changed"), (stored.Code, stored.Kind, stored.Body));
        Assert.Equal(new DateOnly(2026, 5, 12), stored.Date);
    }

    [Fact]
    public async Task Should_FailWithFileName_When_DocumentIsInvalid()
    {
        await using var app = postgres.CreateApp();
        Write("WRONG", "Body");

        Assert.Equal(1, await RunAsync(app.Services, "import-documents", _folder.FullName));

        Assert.Contains("WRONG.md", _error.ToString());
    }

    [Fact]
    public async Task Should_RefuseUnknownCommand_When_Started()
    {
        await using var app = postgres.CreateApp();

        Assert.Equal(2, await RunAsync(app.Services, "import-document"));
        Assert.Equal(2, await RunAsync(app.Services, "create-token", "nimal"));
        Assert.Null(await RunAsync(app.Services, "--urls=http://localhost:1"));
        Assert.Null(await RunAsync(app.Services));
    }

    [Fact]
    public async Task Should_NotCreateToken_When_NotInDevelopment()
    {
        await using var app = PostgresFixture.CreateApp(postgres.OwnerConnectionString, "Production")
            .WithWebHostBuilder(host => host.UseSetting("Authentication:Schemes:Bearer:Authority", "https://login.example.com"));

        Assert.Equal(1, await RunAsync(app.Services, "create-token", "nimal", "payments"));

        Assert.Empty(_output.ToString());
    }

    [Fact]
    public async Task Should_RejectUnknownKind_When_WrittenWithSql()
    {
        await using var app = postgres.CreateApp();
        await using var scope = app.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>().Database;

        var exception = await Assert.ThrowsAsync<PostgresException>(() => database.ExecuteSqlRawAsync(
            """
            INSERT INTO knowledge.documents (code, kind, team, service, title, document_date, body)
            VALUES ('X', 'Other', 'payments', 'api', 'T', '2026-05-12', 'B')
            """));

        Assert.Equal("ck_documents_kind", exception.ConstraintName);
    }

    [Fact]
    public async Task Should_HaveNoMissingMigration_When_ModelIsCompared()
    {
        await using var app = postgres.CreateApp();
        await using var scope = app.Services.CreateAsyncScope();

        Assert.False(scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>().Database.HasPendingModelChanges());
    }

    private Task<int?> RunAsync(IServiceProvider services, params string[] args) =>
        HostCommands.TryRunAsync(services, args, _output, _error);

    private string PathOf(string code) => Path.Combine(_folder.CreateSubdirectory("payments").FullName, $"{code}.md");

    private void Write(string code, string body) => File.WriteAllText(
        PathOf(code),
        $"---\ncode: {code}\nteam: payments\nservice: payments-api\ntitle: Slow payments\ndate: 2026-05-12\n---\n\n{body}\n");
}
