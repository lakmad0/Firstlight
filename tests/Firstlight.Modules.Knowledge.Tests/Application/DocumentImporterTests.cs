using Firstlight.Modules.Knowledge.Application;
using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Tests.Application;

public class DocumentImporterTests
{
    private readonly FakeRepository _repository = new();

    [Fact]
    public async Task Should_AddUpdateRemoveAndKeep_When_FolderChanged()
    {
        await ImportAsync(Documents.Content("RB-PAY-001"), Documents.Content("RB-PAY-002"), Documents.Content("RB-PAY-003"));

        var result = await ImportAsync(
            Documents.Content("RB-PAY-001"),
            Documents.Content("RB-PAY-002", body: "Changed"),
            Documents.Content("RB-PAY-004"));

        Assert.Equal(new ImportResult(Added: 1, Updated: 1, Removed: 1, Unchanged: 1), result);
        Assert.Equal(["RB-PAY-001", "RB-PAY-002", "RB-PAY-004"], _repository.Saved.Select(d => d.Code).Order());
        Assert.Equal("Changed", _repository.Saved.Single(d => d.Code == "RB-PAY-002").Body);
    }

    [Fact]
    public async Task Should_KeepStoredDocuments_When_FolderIsEmpty()
    {
        await ImportAsync(Documents.Content());

        await Assert.ThrowsAsync<InvalidDocumentException>(() => ImportAsync());

        Assert.Single(_repository.Saved);
    }

    [Fact]
    public async Task Should_SaveNothing_When_CodeIsUsedTwice()
    {
        var exception = await Assert.ThrowsAsync<InvalidDocumentException>(
            () => ImportAsync(Documents.Content("RB-PAY-001"), Documents.Content("RB-PAY-001", title: "Other")));

        Assert.Contains("RB-PAY-001", exception.Message);
        Assert.Empty(_repository.Saved);
    }

    private Task<ImportResult> ImportAsync(params DocumentContent[] contents) =>
        new DocumentImporter(new FakeSource(contents), _repository).ImportAsync("samples", CancellationToken.None);

    private sealed class FakeSource(IReadOnlyList<DocumentContent> contents) : IDocumentSource
    {
        public Task<IReadOnlyList<DocumentContent>> ReadAsync(string location, CancellationToken cancellationToken) =>
            Task.FromResult(contents);
    }

    private sealed class FakeRepository : IDocumentRepository
    {
        private readonly List<Document> _pending = [];

        public List<Document> Saved { get; private set; } = [];

        public Task<IReadOnlyList<Document>> ListAsync(CancellationToken cancellationToken)
        {
            _pending.Clear();
            _pending.AddRange(Saved);
            return Task.FromResult<IReadOnlyList<Document>>([.. Saved]);
        }

        public void Add(Document document) => _pending.Add(document);

        public void Remove(Document document) => _pending.Remove(document);

        public Task SaveAsync(CancellationToken cancellationToken)
        {
            Saved = [.. _pending];
            return Task.CompletedTask;
        }
    }
}
