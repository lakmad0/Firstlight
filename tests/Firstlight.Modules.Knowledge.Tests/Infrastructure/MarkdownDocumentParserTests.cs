using Firstlight.Modules.Knowledge.Domain;
using Firstlight.Modules.Knowledge.Infrastructure;

namespace Firstlight.Modules.Knowledge.Tests.Infrastructure;

public class MarkdownDocumentParserTests
{
    private const string Valid = """
        ---
        code: RB-PAY-001
        team: payments
        service: payments-api
        title: Slow payments: first checks
        date: 2026-05-12
        ---

        ## Symptoms

        Slow.

        ---

        More text.
        """;

    [Fact]
    public void Should_ReadHeaderAndBody_When_FileIsValid()
    {
        var content = MarkdownDocumentParser.Parse(Valid);

        Assert.Equal("RB-PAY-001", content.Code);
        Assert.Equal("payments", content.Team);
        Assert.Equal("payments-api", content.Service);
        Assert.Equal("Slow payments: first checks", content.Title);
        Assert.Equal(new DateOnly(2026, 5, 12), content.Date);
        Assert.Equal("## Symptoms\n\nSlow.\n\n---\n\nMore text.", content.Body);
    }

    [Fact]
    public void Should_GiveSameContent_When_LineEndingsDiffer()
    {
        var unix = Valid.ReplaceLineEndings("\n");
        var windows = "\uFEFF" + Valid.ReplaceLineEndings("\r\n");

        Assert.Equal(MarkdownDocumentParser.Parse(unix), MarkdownDocumentParser.Parse(windows));
    }

    [Theory]
    [InlineData("---\n", "")]
    [InlineData("code: RB-PAY-001\n", "")]
    [InlineData("team: payments\n", "team payments\n")]
    [InlineData("team: payments\n", "team: payments\nteam: storefront\n")]
    [InlineData("2026-05-12", "12/05/2026")]
    public void Should_Reject_When_HeaderIsWrong(string original, string replacement)
    {
        var text = Valid.ReplaceLineEndings("\n");
        var position = text.IndexOf(original, StringComparison.Ordinal);
        var broken = text.Remove(position, original.Length).Insert(position, replacement);

        Assert.Throws<InvalidDocumentException>(() => MarkdownDocumentParser.Parse(broken));
    }
}
