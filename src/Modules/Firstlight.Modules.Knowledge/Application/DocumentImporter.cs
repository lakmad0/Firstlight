using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Application;

internal sealed class DocumentImporter(IDocumentSource source, IDocumentRepository repository)
{
    public async Task<ImportResult> ImportAsync(string location, CancellationToken cancellationToken)
    {
        var contents = await source.ReadAsync(location, cancellationToken);
        if (contents.Count == 0)
        {
            throw new InvalidDocumentException($"No documents were found in '{location}'.");
        }

        var duplicate = contents.GroupBy(c => c.Code).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidDocumentException($"The code {duplicate.Key} is used by more than one document.");
        }

        var stored = (await repository.ListAsync(cancellationToken)).ToDictionary(d => d.Code);
        int added = 0, updated = 0, unchanged = 0;
        foreach (var content in contents)
        {
            if (!stored.Remove(content.Code, out var document))
            {
                repository.Add(Document.Create(content));
                added++;
            }
            else if (document.Revise(content))
            {
                updated++;
            }
            else
            {
                unchanged++;
            }
        }

        foreach (var missing in stored.Values)
        {
            repository.Remove(missing);
        }

        await repository.SaveAsync(cancellationToken);
        return new ImportResult(added, updated, stored.Count, unchanged);
    }
}
