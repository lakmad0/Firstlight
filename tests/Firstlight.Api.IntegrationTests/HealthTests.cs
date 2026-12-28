using System.Net;

namespace Firstlight.Api.IntegrationTests;

public sealed class HealthTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task Should_ReturnOk_When_DatabaseIsUp(string path)
    {
        await using var app = postgres.CreateApp();

        var response = await app.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Should_StayLiveButNotReady_When_DatabaseIsDown()
    {
        await using var app = PostgresFixture.CreateApp("Host=127.0.0.1;Port=1;Database=none;Username=none;Timeout=1");
        var client = app.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/health/ready")).StatusCode);
    }
}
