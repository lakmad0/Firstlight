using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Firstlight.Modules.Teams.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateTeams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "teams");

            migrationBuilder.CreateTable(
                name: "teams",
                schema: "teams",
                columns: table => new
                {
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_teams", x => x.name);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "teams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    subject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    display_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "memberships",
                schema: "teams",
                columns: table => new
                {
                    team = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_memberships", x => new { x.user_id, x.team });
                    table.CheckConstraint("ck_memberships_role", "role IN ('Engineer', 'Approver')");
                    table.ForeignKey(
                        name: "fk_memberships_teams",
                        column: x => x.team,
                        principalSchema: "teams",
                        principalTable: "teams",
                        principalColumn: "name",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_memberships_users",
                        column: x => x.user_id,
                        principalSchema: "teams",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_memberships_team",
                schema: "teams",
                table: "memberships",
                column: "team");

            migrationBuilder.CreateIndex(
                name: "ux_users_subject",
                schema: "teams",
                table: "users",
                column: "subject",
                unique: true);

            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'firstlight_app') THEN
                        CREATE ROLE firstlight_app NOLOGIN;
                    END IF;
                END $$;
                """);
            migrationBuilder.Sql("""
                GRANT USAGE ON SCHEMA teams TO firstlight_app;
                GRANT SELECT ON teams.teams, teams.users, teams.memberships TO firstlight_app;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("REVOKE USAGE ON SCHEMA teams FROM firstlight_app;");

            migrationBuilder.DropTable(
                name: "memberships",
                schema: "teams");

            migrationBuilder.DropTable(
                name: "teams",
                schema: "teams");

            migrationBuilder.DropTable(
                name: "users",
                schema: "teams");
        }
    }
}
