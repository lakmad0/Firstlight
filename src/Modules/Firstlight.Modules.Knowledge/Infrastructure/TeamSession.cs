using System.Data.Common;
using Firstlight.Modules.Teams.Contracts;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Firstlight.Modules.Knowledge.Infrastructure;

internal sealed class TeamSession(ICurrentMember member) : DbConnectionInterceptor
{
    public const string Setting = "firstlight.team";

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        if (member.Team is { } team)
        {
            using var command = SetTeam(connection, team);
            command.ExecuteNonQuery();
        }
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        if (member.Team is { } team)
        {
            await using var command = SetTeam(connection, team);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static DbCommand SetTeam(DbConnection connection, string team)
    {
        var command = connection.CreateCommand();
        command.CommandText = $"SELECT set_config('{Setting}', @team, false)";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "team";
        parameter.Value = team;
        command.Parameters.Add(parameter);
        return command;
    }
}
