using System.Text.RegularExpressions;
using Firstlight.Modules.Knowledge.Domain;
using Firstlight.Modules.Knowledge.Infrastructure;

namespace Firstlight.Modules.Knowledge.Tests.Infrastructure;

public partial class SampleDocumentsTests
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "samples");

    [Fact]
    public async Task Should_HaveBothKindsForEveryTeam_When_Read()
    {
        var teams = (await ReadAsync()).GroupBy(d => d.Team).ToList();

        Assert.Equal(["payments", "storefront"], teams.Select(t => t.Key).Order());
        Assert.All(teams, team => Assert.Equal(2, team.Select(d => d.Kind).Distinct().Count()));
    }

    [Fact]
    public async Task Should_MentionOnlyDocumentsOfSameTeam_When_ReferringToCodes()
    {
        var documents = await ReadAsync();
        var teams = documents.ToDictionary(d => d.Code, d => d.Team);

        var broken = documents
            .SelectMany(d => CodePattern().Matches(d.Body).Select(m => (d.Code, d.Team, Mentioned: m.Value)))
            .Where(r => teams.GetValueOrDefault(r.Mentioned) != r.Team)
            .Select(r => $"{r.Code} -> {r.Mentioned}");

        Assert.Empty(broken);
    }

    [Fact]
    public async Task Should_NameFile_When_TeamDoesNotMatchFolder()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var team = root.CreateSubdirectory("storefront");
            await File.WriteAllTextAsync(
                Path.Combine(team.FullName, "wrong.md"),
                "---\ncode: RB-PAY-001\nteam: payments\nservice: api\ntitle: T\ndate: 2026-05-12\n---\nBody");

            var exception = await Assert.ThrowsAsync<InvalidDocumentException>(
                () => new MarkdownDocumentSource().ReadAsync(root.FullName, CancellationToken.None));

            Assert.Contains("wrong.md", exception.Message);
            Assert.Contains("storefront", exception.Message);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task Should_Reject_When_FolderDoesNotExist()
    {
        await Assert.ThrowsAsync<InvalidDocumentException>(
            () => new MarkdownDocumentSource().ReadAsync(Path.Combine(Folder, "missing"), CancellationToken.None));
    }

    private static Task<IReadOnlyList<DocumentContent>> ReadAsync() =>
        new MarkdownDocumentSource().ReadAsync(Folder, CancellationToken.None);

    [GeneratedRegex("(RB|INC)-[A-Z]{3}-[0-9]{3}")]
    private static partial Regex CodePattern();
}
