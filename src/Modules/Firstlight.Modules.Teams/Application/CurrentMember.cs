using Firstlight.Modules.Teams.Contracts;

namespace Firstlight.Modules.Teams.Application;

internal sealed class CurrentMember : ICurrentMember
{
    public Member? Value { get; private set; }

    public string? Team => Value?.Team;

    public void Set(Member member)
    {
        if (Value is not null && Value != member)
        {
            throw new InvalidOperationException("The member of a request cannot change.");
        }

        Value = member;
    }
}
