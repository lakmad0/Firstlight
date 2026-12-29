using Firstlight.Modules.Knowledge.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace Firstlight.Modules.Knowledge.Api;

public static class KnowledgeEndpoints
{
    public static void MapKnowledgeEndpoints(this IEndpointRouteBuilder app)
    {
        var documents = app.MapGroup("/documents");
        documents.MapGet("/", ListAsync);
        documents.MapGet("/{code}", FindAsync);
    }

    private static async Task<Ok<IReadOnlyList<DocumentSummary>>> ListAsync(
        ITeamDocuments documents, CancellationToken cancellationToken) =>
        TypedResults.Ok(await documents.ListAsync(cancellationToken));

    private static async Task<Results<Ok<DocumentDetails>, NotFound>> FindAsync(
        string code, ITeamDocuments documents, CancellationToken cancellationToken) =>
        await documents.FindAsync(code, cancellationToken) is { } document
            ? TypedResults.Ok(document)
            : TypedResults.NotFound();
}
