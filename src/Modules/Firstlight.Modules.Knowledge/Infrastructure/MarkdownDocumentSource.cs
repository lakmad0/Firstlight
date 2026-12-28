using Firstlight.Modules.Knowledge.Application;
using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Infrastructure;

internal sealed class MarkdownDocumentSource : IDocumentSource
{
    public async Task<IReadOnlyList<DocumentContent>> ReadAsync(string location, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(location))
        {
            throw new InvalidDocumentException($"The folder '{location}' does not exist.");
        }

        var documents = new List<DocumentContent>();
        foreach (var teamFolder in Directory.EnumerateDirectories(location).Order(StringComparer.Ordinal))
        {
            foreach (var file in Directory.EnumerateFiles(teamFolder, "*.md", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            {
                documents.Add(await ReadFileAsync(file, Path.GetFileName(teamFolder), cancellationToken));
            }
        }

        return documents;
    }

    private static async Task<DocumentContent> ReadFileAsync(string file, string team, CancellationToken cancellationToken)
    {
        try
        {
            var content = MarkdownDocumentParser.Parse(await File.ReadAllTextAsync(file, cancellationToken));
            return content.Team == team
                ? content
                : throw new InvalidDocumentException($"The team is '{content.Team}' but the file is in the folder of team '{team}'.");
        }
        catch (InvalidDocumentException exception)
        {
            throw new InvalidDocumentException($"{file}: {exception.Message}");
        }
    }
}
