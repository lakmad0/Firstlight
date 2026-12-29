namespace Firstlight.Modules.Teams.Domain;

internal sealed class Team(string name)
{
    public const int NameMaxLength = 50;

    public string Name { get; private set; } = name;
}
