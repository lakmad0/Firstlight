namespace Firstlight.Modules.Knowledge.Domain;

internal sealed class Document
{
    private Document()
    {
    }

    public long Id { get; private set; }

    public string Code { get; private set; } = "";

    public DocumentKind Kind { get; private set; }

    public string Team { get; private set; } = "";

    public string Service { get; private set; } = "";

    public string Title { get; private set; } = "";

    public DateOnly Date { get; private set; }

    public string Body { get; private set; } = "";

    public static Document Create(DocumentContent content)
    {
        var document = new Document { Code = content.Code, Kind = content.Kind, Team = content.Team };
        document.Apply(content);
        return document;
    }

    public bool Revise(DocumentContent content)
    {
        if (content.Code != Code)
        {
            throw new InvalidOperationException($"{content.Code} cannot revise {Code}.");
        }

        if (content.Team != Team)
        {
            throw new InvalidDocumentException($"{Code} belongs to team {Team} and cannot move to {content.Team}. Use a new code.");
        }

        if (content.Service == Service && content.Title == Title && content.Date == Date && content.Body == Body)
        {
            return false;
        }

        Apply(content);
        return true;
    }

    private void Apply(DocumentContent content)
    {
        Service = content.Service;
        Title = content.Title;
        Date = content.Date;
        Body = content.Body;
    }
}
