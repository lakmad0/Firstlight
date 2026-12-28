using Firstlight.Api;
using Firstlight.Modules.Knowledge;

const string connectionStringName = "Firstlight";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReadinessChecks(connectionStringName);
builder.Services.AddKnowledgeModule(connectionStringName);

var app = builder.Build();

if (await HostCommands.TryRunAsync(app.Services, args, Console.Out, Console.Error) is { } exitCode)
{
    return exitCode;
}

app.MapHealthEndpoints();

await app.RunAsync();
return 0;

public partial class Program;
