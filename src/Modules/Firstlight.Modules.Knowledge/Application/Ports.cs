using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Application;

internal interface IDocumentSource
{
    Task<IReadOnlyList<DocumentContent>> ReadAsync(string location, CancellationToken cancellationToken);
}

internal interface IDocumentRepository
{
    Task<IReadOnlyList<Document>> ListAsync(CancellationToken cancellationToken);

    void Add(Document document);

    void Remove(Document document);

    Task SaveAsync(CancellationToken cancellationToken);
}
