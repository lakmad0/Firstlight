using Firstlight.Modules.Knowledge.Application;
using Microsoft.EntityFrameworkCore;

namespace Firstlight.Modules.Knowledge.Infrastructure;

internal sealed class EfTeamDocuments(KnowledgeDbContext context) : ITeamDocuments
{
    public async Task<IReadOnlyList<DocumentSummary>> ListAsync(CancellationToken cancellationToken) =>
        await context.Documents
            .OrderBy(d => d.Code)
            .Select(d => new DocumentSummary(d.Code, d.Kind, d.Service, d.Title, d.Date))
            .ToListAsync(cancellationToken);

    public Task<DocumentDetails?> FindAsync(string code, CancellationToken cancellationToken) =>
        context.Documents
            .Where(d => d.Code == code)
            .Select(d => new DocumentDetails(d.Code, d.Kind, d.Service, d.Title, d.Date, d.Body))
            .SingleOrDefaultAsync(cancellationToken);
}
