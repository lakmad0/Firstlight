namespace Firstlight.Modules.Teams.Domain;

internal sealed class User(string subject, string displayName)
{
    public const int SubjectMaxLength = 200;
    public const int DisplayNameMaxLength = 100;

    public long Id { get; private set; }

    public string Subject { get; private set; } = subject;

    public string DisplayName { get; private set; } = displayName;
}
