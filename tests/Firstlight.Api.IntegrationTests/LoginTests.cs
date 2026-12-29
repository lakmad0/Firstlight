using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace Firstlight.Api.IntegrationTests;

public sealed class LoginTests(TeamsFixture fixture) : IClassFixture<TeamsFixture>
{
    public static TheoryData<string, TokenOptions> RejectedTokens => new()
    {
        { "signed with another key", new TokenOptions { Key = TestTokens.NewKey() } },
        { "made for another API", new TokenOptions { Audience = "other-api" } },
        { "from another login server", new TokenOptions { Issuer = "someone-else" } },
        { "algorithm not allowed", new TokenOptions { Algorithm = SecurityAlgorithms.HmacSha384 } },
        { "expired three minutes ago", new TokenOptions { ExpiresIn = TimeSpan.FromMinutes(-3) } },
    };

    [Theory]
    [MemberData(nameof(RejectedTokens), DisableDiscoveryEnumeration = true)]
    public async Task Should_Return401_When_TokenIsNotValid(string reason, TokenOptions options)
    {
        var response = await fixture.ClientWith(TestTokens.Create("nimal", "payments", options)).GetAsync("/me");

        Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, $"{reason}: {response.StatusCode}");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Should_Return401_When_TeamInTokenIsEdited(bool unsigned)
    {
        var parts = TestTokens.Create("kamani", "payments").Split('.');
        var edited = TestTokens.Create("kamani", "storefront", new TokenOptions { Key = TestTokens.NewKey() }).Split('.')[1];
        var forged = unsigned
            ? $"{Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes("""{"alg":"none","typ":"JWT"}"""))}.{edited}."
            : $"{parts[0]}.{edited}.{parts[2]}";

        var response = await fixture.ClientWith(forged).GetAsync("/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/me")]
    [InlineData("/documents")]
    [InlineData("/documents/RB-PAY-001")]
    public async Task Should_Return401_When_NoTokenIsSent(string path)
    {
        var response = await fixture.App.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("nimal", "storefront")]
    [InlineData("stranger", "payments")]
    [InlineData("nimal", null)]
    public async Task Should_Return403_When_UserIsNotMemberOfTeam(string subject, string? team)
    {
        var response = await fixture.ClientFor(subject, team).GetAsync("/documents");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("payments", "Approver")]
    [InlineData("storefront", "Engineer")]
    public async Task Should_ReadRoleOfChosenTeam_When_UserIsInTwoTeams(string team, string role)
    {
        var me = await fixture.ClientFor("kamani", team).GetFromJsonAsync<JsonElement>("/me");

        Assert.Equal("Kamani", me.GetProperty("name").GetString());
        Assert.Equal(team, me.GetProperty("team").GetString());
        Assert.Equal(role, me.GetProperty("role").GetString());
    }

    [Fact]
    public async Task Should_LoseAccessWithSameToken_When_MembershipIsRemoved()
    {
        await fixture.ExecuteAsOwnerAsync(
            """
            INSERT INTO teams.users (subject, display_name) VALUES ('leaver', 'Leaver');
            INSERT INTO teams.memberships (user_id, team, role) SELECT id, 'payments', 'Engineer' FROM teams.users WHERE subject = 'leaver';
            """);
        var client = fixture.ClientFor("leaver", "payments");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/me")).StatusCode);

        await fixture.ExecuteAsOwnerAsync("DELETE FROM teams.users WHERE subject = 'leaver'");

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/me")).StatusCode);
    }

    [Fact]
    public async Task Should_LogIn_When_TokenComesFromCommand()
    {
        using var output = new StringWriter();
        Assert.Equal(0, await HostCommands.TryRunAsync(
            fixture.App.Services, ["create-token", "nimal", "payments"], output, TextWriter.Null));

        var response = await fixture.ClientWith(output.ToString().Trim()).GetAsync("/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Should_RefuseToStart_When_ProductionHasNoLoginServer()
    {
        await using var app = PostgresFixture.CreateApp(fixture.Postgres.ApiConnectionString, "Production");

        var error = Assert.ThrowsAny<Exception>(() => app.CreateClient());

        Assert.Contains("Authentication:Schemes:Bearer:Authority", error.ToString());
    }
}
