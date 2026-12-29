using Firstlight.Modules.Knowledge.Application;
using Firstlight.Modules.Knowledge.Domain;
using Microsoft.EntityFrameworkCore;

namespace Firstlight.Modules.Knowledge.Infrastructure;

internal sealed class EfDocumentRepository(KnowledgeDbContext context) : IDocumentRepository
{
    public async Task<IReadOnlyList<Document>> ListAsync(CancellationToken cancellationToken) =>
        await context.Documents.IgnoreQueryFilters().ToListAsync(cancellationToken);

    public void Add(Document document) => context.Documents.Add(document);

    public void Remove(Document document) => context.Documents.Remove(document);

    public Task SaveAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
