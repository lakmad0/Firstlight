using Firstlight.Modules.Knowledge;
using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Api;

internal static class HostCommands
{
    public static async Task<int?> TryRunAsync(IServiceProvider services, string[] args, TextWriter output, TextWriter error)
    {
        switch (args)
        {
            case ["migrate"]:
                await services.MigrateKnowledgeAsync();
                await output.WriteLineAsync("The database is up to date.");
                return 0;

            case ["import-documents", var folder]:
                try
                {
                    var result = await services.ImportDocumentsAsync(folder);
                    await output.WriteLineAsync(
                        $"Added {result.Added}, updated {result.Updated}, removed {result.Removed}, unchanged {result.Unchanged}.");
                    return 0;
                }
                catch (InvalidDocumentException exception)
                {
                    await error.WriteLineAsync(exception.Message);
                    return 1;
                }

            case [var command, ..] when !command.StartsWith('-'):
                await error.WriteLineAsync($"Unknown command '{string.Join(' ', args)}'. Use: migrate | import-documents <folder>");
                return 2;

            default:
                return null;
        }
    }
}
