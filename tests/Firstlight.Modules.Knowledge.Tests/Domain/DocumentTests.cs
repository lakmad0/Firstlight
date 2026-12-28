using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Tests.Domain;

public class DocumentTests
{
    [Theory]
    [InlineData("RB-PAY-001", "Runbook")]
    [InlineData("INC-PAY-001", "Incident")]
    public void Should_TakeKindFromCode_When_Created(string code, string kind)
    {
        var document = Document.Create(Documents.Content(code));

        Assert.Equal(kind, document.Kind.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("PAY-001")]
    [InlineData("RB-pay-001")]
    [InlineData("RB-PAY-01")]
    [InlineData("RB-PAY-001\n")]
    public void Should_Reject_When_CodeIsMalformed(string code)
    {
        Assert.Throws<InvalidDocumentException>(() => Documents.Content(code));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Payments")]
    [InlineData("payments team")]
    public void Should_Reject_When_NameIsMalformed(string name)
    {
        Assert.Throws<InvalidDocumentException>(() => Documents.Content(team: name));
        Assert.Throws<InvalidDocumentException>(() => Documents.Content(service: name));
    }

    [Fact]
    public void Should_Reject_When_NameIsTooLong()
    {
        Assert.Equal(50, Documents.Content(team: new string('a', 50)).Team.Length);
        Assert.Throws<InvalidDocumentException>(() => Documents.Content(team: new string('a', 51)));
    }

    [Fact]
    public void Should_Reject_When_TitleOrBodyIsBlank()
    {
        Assert.Throws<InvalidDocumentException>(() => Documents.Content(title: " "));
        Assert.Throws<InvalidDocumentException>(() => Documents.Content(body: ""));
    }

    [Fact]
    public void Should_Reject_When_TitleIsTooLong()
    {
        Assert.Equal(200, Documents.Content(title: new string('a', 200)).Title.Length);
        Assert.Throws<InvalidDocumentException>(() => Documents.Content(title: new string('a', 201)));
    }

    [Fact]
    public void Should_ReportNoChange_When_RevisedWithSameContent()
    {
        var document = Document.Create(Documents.Content());

        Assert.False(document.Revise(Documents.Content()));
    }

    public static TheoryData<string> ChangedFields => ["service", "title", "date", "body"];

    [Theory]
    [MemberData(nameof(ChangedFields))]
    public void Should_TakeNewValue_When_OneFieldChanges(string field)
    {
        var document = Document.Create(Documents.Content());
        var revised = field switch
        {
            "service" => Documents.Content(service: "ledger-worker"),
            "title" => Documents.Content(title: "New title"),
            "date" => Documents.Content(date: "2026-06-01"),
            _ => Documents.Content(body: "New body"),
        };

        Assert.True(document.Revise(revised));
        Assert.Equal(
            (revised.Service, revised.Title, revised.Date, revised.Body),
            (document.Service, document.Title, document.Date, document.Body));
    }

    [Fact]
    public void Should_Reject_When_MovedToAnotherTeam()
    {
        var document = Document.Create(Documents.Content(team: "payments"));

        Assert.Throws<InvalidDocumentException>(() => document.Revise(Documents.Content(team: "storefront")));
        Assert.Equal("payments", document.Team);
    }

    [Fact]
    public void Should_Reject_When_RevisedWithAnotherCode()
    {
        var document = Document.Create(Documents.Content("RB-PAY-001"));

        Assert.Throws<InvalidOperationException>(() => document.Revise(Documents.Content("RB-PAY-002")));
    }
}
