namespace Firstlight.Modules.Teams.Domain;

internal sealed class Membership(string team, long userId, Role role)
{
    public string Team { get; private set; } = team;

    public long UserId { get; private set; } = userId;

    public Role Role { get; private set; } = role;
}
