using System.Text.RegularExpressions;

namespace Firstlight.Modules.Knowledge.Domain;

internal sealed partial record DocumentContent
{
    public const int CodeMaxLength = 20;
    public const int NameMaxLength = 50;
    public const int TitleMaxLength = 200;

    public DocumentContent(string code, string team, string service, string title, DateOnly date, string body)
    {
        Code = code;
        Kind = KindOf(code);
        Team = Name(team, "team");
        Service = Name(service, "service");
        Title = Required(title, "title", TitleMaxLength);
        Date = date;
        Body = Required(body, "body", int.MaxValue);
    }

    public string Code { get; }

    public DocumentKind Kind { get; }

    public string Team { get; }

    public string Service { get; }

    public string Title { get; }

    public DateOnly Date { get; }

    public string Body { get; }

    private static DocumentKind KindOf(string code)
    {
        if (code.Length > CodeMaxLength || !CodePattern().IsMatch(code))
        {
            throw new InvalidDocumentException($"The code '{code}' must look like RB-PAY-001 or INC-PAY-001.");
        }

        return code.StartsWith("RB-", StringComparison.Ordinal) ? DocumentKind.Runbook : DocumentKind.Incident;
    }

    private static string Name(string value, string field)
    {
        if (value.Length > NameMaxLength || !NamePattern().IsMatch(value))
        {
            throw new InvalidDocumentException($"The {field} '{value}' may use only small letters, digits and hyphens.");
        }

        return value;
    }

    private static string Required(string value, string field, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidDocumentException($"The {field} is missing.");
        }

        return value.Length <= maxLength
            ? value
            : throw new InvalidDocumentException($"The {field} is longer than {maxLength} characters.");
    }

    [GeneratedRegex(@"^(RB|INC)-[A-Z]{3}-[0-9]{3}\z")]
    private static partial Regex CodePattern();

    [GeneratedRegex(@"^[a-z0-9]+(-[a-z0-9]+)*\z")]
    private static partial Regex NamePattern();
}
