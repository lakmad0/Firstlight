using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Firstlight.Modules.Knowledge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ProtectDocumentsByTeam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'firstlight_app') THEN
                        CREATE ROLE firstlight_app NOLOGIN;
                    END IF;
                END $$;
                """);
            migrationBuilder.Sql("""
                GRANT USAGE ON SCHEMA knowledge TO firstlight_app;
                GRANT SELECT ON knowledge.documents TO firstlight_app;
                """);
            migrationBuilder.Sql("""
                ALTER TABLE knowledge.documents ENABLE ROW LEVEL SECURITY;
                CREATE POLICY own_team ON knowledge.documents
                    FOR SELECT TO firstlight_app
                    USING (team = current_setting('firstlight.team', true));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP POLICY own_team ON knowledge.documents;
                ALTER TABLE knowledge.documents DISABLE ROW LEVEL SECURITY;
                REVOKE SELECT ON knowledge.documents FROM firstlight_app;
                REVOKE USAGE ON SCHEMA knowledge FROM firstlight_app;
                """);
        }
    }
}
