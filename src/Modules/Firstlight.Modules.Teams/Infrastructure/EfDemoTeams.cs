using Firstlight.Modules.Teams.Application;
using Firstlight.Modules.Teams.Domain;
using Microsoft.EntityFrameworkCore;

namespace Firstlight.Modules.Teams.Infrastructure;

internal sealed class EfDemoTeams(TeamsDbContext context) : IDemoTeams
{
    private const string Payments = "payments";
    private const string Storefront = "storefront";

    public async Task<bool> AddAsync(CancellationToken cancellationToken)
    {
        if (await context.Teams.AnyAsync(cancellationToken))
        {
            return false;
        }

        var nimal = new User("nimal", "Nimal");
        var kamani = new User("kamani", "Kamani");
        var ruwan = new User("ruwan", "Ruwan");
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.AddRange(new Team(Payments), new Team(Storefront), nimal, kamani, ruwan);
        await context.SaveChangesAsync(cancellationToken);

        context.AddRange(
            new Membership(Payments, nimal.Id, Role.Engineer),
            new Membership(Payments, kamani.Id, Role.Approver),
            new Membership(Storefront, kamani.Id, Role.Engineer),
            new Membership(Storefront, ruwan.Id, Role.Approver));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
