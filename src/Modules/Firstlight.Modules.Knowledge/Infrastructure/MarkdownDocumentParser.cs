using System.Globalization;
using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Infrastructure;

internal static class MarkdownDocumentParser
{
    private const string Fence = "---\n";

    public static DocumentContent Parse(string text)
    {
        var normalized = text.TrimStart('\uFEFF').ReplaceLineEndings("\n");
        var end = normalized.IndexOf("\n" + Fence, StringComparison.Ordinal);
        if (!normalized.StartsWith(Fence, StringComparison.Ordinal) || end < 0)
        {
            throw new InvalidDocumentException("The file must start with a header between two '---' lines.");
        }

        var header = ParseHeader(normalized[Fence.Length..(end + 1)]);
        return new DocumentContent(
            Field(header, "code"),
            Field(header, "team"),
            Field(header, "service"),
            Field(header, "title"),
            Date(Field(header, "date")),
            normalized[(end + 1 + Fence.Length)..].Trim());
    }

    private static Dictionary<string, string> ParseHeader(string header)
    {
        var fields = new Dictionary<string, string>();
        foreach (var line in header.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = line.IndexOf(':');
            if (separator < 0 || !fields.TryAdd(line[..separator].Trim(), line[(separator + 1)..].Trim()))
            {
                throw new InvalidDocumentException($"The header line '{line}' is not a new 'name: value' pair.");
            }
        }

        return fields;
    }

    private static string Field(Dictionary<string, string> header, string name) =>
        header.TryGetValue(name, out var value) ? value : throw new InvalidDocumentException($"The header has no '{name}'.");

    private static DateOnly Date(string value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : throw new InvalidDocumentException($"The date '{value}' must look like 2026-12-28.");
}
