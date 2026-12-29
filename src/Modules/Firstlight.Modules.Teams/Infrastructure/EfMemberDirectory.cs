using Firstlight.Modules.Teams.Application;
using Microsoft.EntityFrameworkCore;

namespace Firstlight.Modules.Teams.Infrastructure;

internal sealed class EfMemberDirectory(TeamsDbContext context) : IMemberDirectory
{
    public Task<Member?> FindAsync(string subject, string team, CancellationToken cancellationToken) =>
        (from user in context.Users
         join membership in context.Memberships on user.Id equals membership.UserId
         where user.Subject == subject && membership.Team == team
         select new Member(user.DisplayName, membership.Team, membership.Role))
        .SingleOrDefaultAsync(cancellationToken);
}
