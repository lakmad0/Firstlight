using System.Security.Claims;
using Firstlight.Modules.Teams.Api;
using Firstlight.Modules.Teams.Application;
using Firstlight.Modules.Teams.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging.Abstractions;

namespace Firstlight.Modules.Teams.Tests.Api;

public class MembershipHandlerTests
{
    private static readonly Member Nimal = new("Nimal", "payments", Role.Engineer);

    private readonly CurrentMember _current = new();
    private readonly FakeDirectory _directory = new();

    [Fact]
    public async Task Should_SetCurrentMember_When_UserBelongsToTeam()
    {
        var context = await HandleAsync(new Claim("sub", "nimal"), new Claim("team", "payments"));

        Assert.True(context.HasSucceeded);
        Assert.Equal(Nimal, _current.Value);
        Assert.Equal("payments", _current.Team);
    }

    [Theory]
    [InlineData("nimal", "storefront")]
    [InlineData("stranger", "payments")]
    public async Task Should_Refuse_When_UserDoesNotBelongToTeam(string subject, string team)
    {
        var context = await HandleAsync(new Claim("sub", subject), new Claim("team", team));

        Assert.True(context.HasFailed);
        Assert.Null(_current.Team);
    }

    [Theory]
    [InlineData("sub", "nimal")]
    [InlineData("team", "payments")]
    public async Task Should_RefuseWithoutLookup_When_ClaimIsMissing(string claim, string value)
    {
        var context = await HandleAsync(new Claim(claim, value));

        Assert.True(context.HasFailed);
        Assert.Equal(0, _directory.Lookups);
    }

    [Fact]
    public async Task Should_NotSucceed_When_NotLoggedIn()
    {
        var context = await HandleAsync(new ClaimsPrincipal(new ClaimsIdentity()));

        Assert.False(context.HasSucceeded);
        Assert.Equal(0, _directory.Lookups);
    }

    [Fact]
    public void Should_Refuse_When_MemberChangesDuringRequest()
    {
        _current.Set(Nimal);
        _current.Set(Nimal with { });

        Assert.Throws<InvalidOperationException>(() => _current.Set(Nimal with { Team = "storefront" }));
        Assert.Equal("payments", _current.Team);
    }

    private Task<AuthorizationHandlerContext> HandleAsync(params Claim[] claims) =>
        HandleAsync(new ClaimsPrincipal(new ClaimsIdentity(claims, "test")));

    private async Task<AuthorizationHandlerContext> HandleAsync(ClaimsPrincipal user)
    {
        var context = new AuthorizationHandlerContext([new MembershipRequirement()], user, resource: null);
        await new MembershipHandler(_directory, _current, NullLogger<MembershipHandler>.Instance).HandleAsync(context);
        return context;
    }

    private sealed class FakeDirectory : IMemberDirectory
    {
        public int Lookups { get; private set; }

        public Task<Member?> FindAsync(string subject, string team, CancellationToken cancellationToken)
        {
            Lookups++;
            return Task.FromResult(subject == "nimal" && team == Nimal.Team ? Nimal : null);
        }
    }
}
