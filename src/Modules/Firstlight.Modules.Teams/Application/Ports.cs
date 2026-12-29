namespace Firstlight.Modules.Teams.Application;

internal interface IMemberDirectory
{
    Task<Member?> FindAsync(string subject, string team, CancellationToken cancellationToken);
}

internal interface IDemoTeams
{
    Task<bool> AddAsync(CancellationToken cancellationToken);
}
