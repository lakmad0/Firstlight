using Firstlight.Modules.Knowledge.Domain;
using Firstlight.Modules.Teams.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Firstlight.Modules.Knowledge.Infrastructure;

internal sealed class KnowledgeDbContext(DbContextOptions<KnowledgeDbContext> options, ICurrentMember member)
    : DbContext(options)
{
    public const string Schema = "knowledge";

    public DbSet<Document> Documents => Set<Document>();

    private string? CurrentTeam => member.Team;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Document>(document =>
        {
            document.ToTable("documents", table =>
                table.HasCheckConstraint("ck_documents_kind", "kind IN ('Runbook', 'Incident')"));
            document.HasQueryFilter(d => d.Team == CurrentTeam);
            document.HasKey(d => d.Id).HasName("pk_documents");
            document.HasIndex(d => d.Code).IsUnique().HasDatabaseName("ux_documents_code");
            document.HasIndex(d => d.Team).HasDatabaseName("ix_documents_team");

            document.Property(d => d.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            document.Property(d => d.Code).HasColumnName("code").HasMaxLength(DocumentContent.CodeMaxLength);
            document.Property(d => d.Kind).HasColumnName("kind").HasConversion<string>().HasMaxLength(20);
            document.Property(d => d.Team).HasColumnName("team").HasMaxLength(DocumentContent.NameMaxLength);
            document.Property(d => d.Service).HasColumnName("service").HasMaxLength(DocumentContent.NameMaxLength);
            document.Property(d => d.Title).HasColumnName("title").HasMaxLength(DocumentContent.TitleMaxLength);
            document.Property(d => d.Date).HasColumnName("document_date");
            document.Property(d => d.Body).HasColumnName("body");
        });
    }
}
