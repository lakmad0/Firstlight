using Firstlight.Modules.Teams.Domain;
using Microsoft.EntityFrameworkCore;

namespace Firstlight.Modules.Teams.Infrastructure;

internal sealed class TeamsDbContext(DbContextOptions<TeamsDbContext> options) : DbContext(options)
{
    public const string Schema = "teams";

    public DbSet<Team> Teams => Set<Team>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Membership> Memberships => Set<Membership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Team>(team =>
        {
            team.ToTable("teams");
            team.HasKey(t => t.Name).HasName("pk_teams");
            team.Property(t => t.Name).HasColumnName("name").HasMaxLength(Team.NameMaxLength);
        });

        modelBuilder.Entity<User>(user =>
        {
            user.ToTable("users");
            user.HasKey(u => u.Id).HasName("pk_users");
            user.HasIndex(u => u.Subject).IsUnique().HasDatabaseName("ux_users_subject");
            user.Property(u => u.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            user.Property(u => u.Subject).HasColumnName("subject").HasMaxLength(User.SubjectMaxLength);
            user.Property(u => u.DisplayName).HasColumnName("display_name").HasMaxLength(User.DisplayNameMaxLength);
        });

        modelBuilder.Entity<Membership>(membership =>
        {
            membership.ToTable("memberships", table =>
                table.HasCheckConstraint("ck_memberships_role", "role IN ('Engineer', 'Approver')"));
            membership.HasKey(m => new { m.UserId, m.Team }).HasName("pk_memberships");
            membership.HasIndex(m => m.Team).HasDatabaseName("ix_memberships_team");
            membership.Property(m => m.UserId).HasColumnName("user_id");
            membership.Property(m => m.Team).HasColumnName("team").HasMaxLength(Team.NameMaxLength);
            membership.Property(m => m.Role).HasColumnName("role").HasConversion<string>().HasMaxLength(20);
            membership.HasOne<User>().WithMany().HasForeignKey(m => m.UserId)
                .HasConstraintName("fk_memberships_users").OnDelete(DeleteBehavior.Cascade);
            membership.HasOne<Team>().WithMany().HasForeignKey(m => m.Team)
                .HasConstraintName("fk_memberships_teams").OnDelete(DeleteBehavior.Restrict);
        });
    }
}
