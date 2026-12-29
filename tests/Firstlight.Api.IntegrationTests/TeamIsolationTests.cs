using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Firstlight.Modules.Knowledge.Infrastructure;
using Firstlight.Modules.Teams;
using Firstlight.Modules.Teams.Application;
using Firstlight.Modules.Teams.Domain;
using Firstlight.Modules.Teams.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Firstlight.Api.IntegrationTests;

public sealed class TeamIsolationTests(TeamsFixture fixture) : IClassFixture<TeamsFixture>
{
    [Theory]
    [InlineData("payments", "INC-PAY-001,RB-PAY-001")]
    [InlineData("storefront", "RB-STO-001")]
    public async Task Should_ListOnlyOwnDocuments_When_TeamAsks(string team, string expected)
    {
        var documents = await fixture.ClientFor("kamani", team).GetFromJsonAsync<JsonElement>("/documents");

        Assert.Equal(expected, string.Join(',', documents.EnumerateArray().Select(d => d.GetProperty("code").GetString())));
    }

    [Fact]
    public async Task Should_ReturnDocument_When_ItBelongsToTeam()
    {
        var document = await fixture.ClientFor("nimal", "payments").GetFromJsonAsync<JsonElement>("/documents/RB-PAY-001");

        Assert.Equal("Runbook", document.GetProperty("kind").GetString());
        Assert.Equal("Body of RB-PAY-001", document.GetProperty("body").GetString());
    }

    [Theory]
    [InlineData("RB-STO-001")]
    [InlineData("RB-PAY-999")]
    public async Task Should_AnswerTheSame_When_DocumentIsForeignOrMissing(string code)
    {
        var response = await fixture.ClientFor("nimal", "payments").GetAsync($"/documents/{code}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.DoesNotContain("storefront", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Should_StillHideOtherTeam_When_QueryForgetsFilter()
    {
        await using var scope = ScopeOf("payments");
        var context = scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>();

        var teams = await context.Documents.IgnoreQueryFilters().Select(d => d.Team).ToListAsync();
        var withSql = await context.Database.SqlQueryRaw<int>("SELECT count(*)::int AS \"Value\" FROM knowledge.documents").SingleAsync();

        Assert.Equal(["payments", "payments"], teams);
        Assert.Equal(2, withSql);
    }

    [Fact]
    public async Task Should_FilterInQuery_When_DatabaseAccountSeesEverything()
    {
        await using var owner = fixture.Postgres.CreateApp();
        await using var scope = ScopeOf("payments", owner.Services);
        var context = scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>();

        Assert.Equal(3, await context.Documents.IgnoreQueryFilters().CountAsync());
        Assert.Equal(2, await context.Documents.CountAsync());
    }

    [Fact]
    public async Task Should_ReturnNothing_When_NoTeamIsSet()
    {
        await using var scope = fixture.App.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>();

        Assert.Equal(0, await context.Documents.IgnoreQueryFilters().CountAsync());
    }

    [Fact]
    public async Task Should_ForgetTeam_When_ConnectionReturnsToPool()
    {
        var builder = new NpgsqlConnectionStringBuilder(fixture.Postgres.ApiConnectionString) { MaxPoolSize = 1 };
        await using var app = PostgresFixture.CreateApp(builder.ConnectionString);
        await using (var first = ScopeOf("payments", app.Services))
        {
            Assert.Equal(2, await first.ServiceProvider.GetRequiredService<KnowledgeDbContext>().Documents.CountAsync());
        }

        await using var second = app.Services.CreateAsyncScope();
        var context = second.ServiceProvider.GetRequiredService<KnowledgeDbContext>();

        Assert.Equal(0, await context.Documents.IgnoreQueryFilters().CountAsync());
    }

    [Theory]
    [InlineData("UPDATE knowledge.documents SET team = 'storefront'")]
    [InlineData("DELETE FROM knowledge.documents")]
    [InlineData("INSERT INTO teams.memberships (user_id, team, role) VALUES (1, 'storefront', 'Approver')")]
    [InlineData("ALTER TABLE knowledge.documents DISABLE ROW LEVEL SECURITY")]
    [InlineData("DROP POLICY own_team ON knowledge.documents")]
    [InlineData("SET ROLE postgres")]
    public async Task Should_BeRefusedByDatabase_When_ApiAccountDoesMoreThanRead(string sql)
    {
        await using var scope = ScopeOf("payments");
        var database = scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>().Database;

        var exception = await Assert.ThrowsAsync<PostgresException>(() => database.ExecuteSqlRawAsync(sql));

        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, exception.SqlState);
    }

    [Fact]
    public async Task Should_ChangeNothing_When_SetupRunsAgain()
    {
        await using var owner = fixture.Postgres.CreateApp();

        Assert.False(await owner.Services.AddDemoTeamsAsync());
        await fixture.Postgres.CreateApiLoginAsync();

        Assert.Equal(HttpStatusCode.OK, (await fixture.ClientFor("nimal", "payments").GetAsync("/documents")).StatusCode);
    }

    [Fact]
    public async Task Should_HaveNoMissingMigration_When_TeamsModelIsCompared()
    {
        await using var scope = fixture.App.Services.CreateAsyncScope();

        Assert.False(scope.ServiceProvider.GetRequiredService<TeamsDbContext>().Database.HasPendingModelChanges());
    }

    private AsyncServiceScope ScopeOf(string team, IServiceProvider? services = null)
    {
        var scope = (services ?? fixture.App.Services).CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CurrentMember>().Set(new Member("Test", team, Role.Engineer));
        return scope;
    }
}
