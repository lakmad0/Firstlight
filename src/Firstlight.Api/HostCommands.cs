using Firstlight.Api.Auth;
using Firstlight.Modules.Knowledge;
using Firstlight.Modules.Knowledge.Domain;
using Firstlight.Modules.Teams;

namespace Firstlight.Api;

internal static class HostCommands
{
    public static async Task<int?> TryRunAsync(IServiceProvider services, string[] args, TextWriter output, TextWriter error)
    {
        switch (args)
        {
            case ["migrate"]:
                await services.MigrateTeamsAsync();
                await services.MigrateKnowledgeAsync();
                await output.WriteLineAsync("The database is up to date.");
                return 0;

            case ["add-demo-teams"]:
                await output.WriteLineAsync(await services.AddDemoTeamsAsync()
                    ? "The demo teams were added."
                    : "Teams exist already. Nothing was changed.");
                return 0;

            case ["create-token", var subject, var team]:
                if (!services.GetRequiredService<IHostEnvironment>().IsDevelopment())
                {
                    await error.WriteLineAsync("Local tokens can be created only in Development.");
                    return 1;
                }

                await output.WriteLineAsync(LocalTokens.Create(services.GetRequiredService<IConfiguration>(), subject, team));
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
                await error.WriteLineAsync(
                    $"Unknown command '{string.Join(' ', args)}'. " +
                    "Use: migrate | add-demo-teams | import-documents <folder> | create-token <user> <team>");
                return 2;

            default:
                return null;
        }
    }
}
