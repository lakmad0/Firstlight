using Firstlight.Api;
using Firstlight.Api.Auth;
using Firstlight.Modules.Knowledge;
using Firstlight.Modules.Knowledge.Api;
using Firstlight.Modules.Teams;
using Firstlight.Modules.Teams.Api;

const string connectionStringName = "Firstlight";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReadinessChecks(connectionStringName);
builder.Services.AddProblemDetails();
builder.AddJwtAuthentication();
builder.Services.AddTeamsModule(connectionStringName);
builder.Services.AddKnowledgeModule(connectionStringName);

var app = builder.Build();

if (await HostCommands.TryRunAsync(app.Services, args, Console.Out, Console.Error) is { } exitCode)
{
    return exitCode;
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthEndpoints();
app.MapTeamsEndpoints();
app.MapKnowledgeEndpoints();

await app.RunAsync();
return 0;

public partial class Program;
