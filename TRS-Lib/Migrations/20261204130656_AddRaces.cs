using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class AddRaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RaceCategoryLinks_Events_RaceId",
                table: "RaceCategoryLinks");

            migrationBuilder.DropForeignKey(
                name: "FK_RaceDistances_Events_RaceId",
                table: "RaceDistances");

            migrationBuilder.RenameColumn(
                name: "RaceId",
                table: "RaceDistances",
                newName: "RaceEditionId");

            migrationBuilder.RenameIndex(
                name: "IX_RaceDistances_RaceId",
                table: "RaceDistances",
                newName: "IX_RaceDistances_RaceEditionId");

            migrationBuilder.RenameColumn(
                name: "RaceId",
                table: "RaceCategoryLinks",
                newName: "RaceEditionId");

            migrationBuilder.AddColumn<int>(
                name: "RaceId",
                table: "Events",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Races",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Races", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Events_RaceId",
                table: "Events",
                column: "RaceId");

            // Race rows become race editions, and each existing edition gets its own race with the same name
            migrationBuilder.Sql("""
                UPDATE "Events" SET "EventType" = 'RaceEdition' WHERE "EventType" = 'Race';

                DO $$
                DECLARE
                    edition record;
                    new_race_id integer;
                BEGIN
                    FOR edition IN SELECT "Id", "Name" FROM "Events" WHERE "EventType" = 'RaceEdition' ORDER BY "Id" LOOP
                        INSERT INTO "Races" ("Name") VALUES (edition."Name") RETURNING "Id" INTO new_race_id;
                        UPDATE "Events" SET "RaceId" = new_race_id WHERE "Id" = edition."Id";
                    END LOOP;
                END $$;
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Events_RaceEdition_Has_Race",
                table: "Events",
                sql: "\"EventType\" <> 'RaceEdition' OR \"RaceId\" IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Races_RaceId",
                table: "Events",
                column: "RaceId",
                principalTable: "Races",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RaceCategoryLinks_Events_RaceEditionId",
                table: "RaceCategoryLinks",
                column: "RaceEditionId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RaceDistances_Events_RaceEditionId",
                table: "RaceDistances",
                column: "RaceEditionId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_Races_RaceId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_RaceCategoryLinks_Events_RaceEditionId",
                table: "RaceCategoryLinks");

            migrationBuilder.DropForeignKey(
                name: "FK_RaceDistances_Events_RaceEditionId",
                table: "RaceDistances");

            migrationBuilder.DropTable(
                name: "Races");

            migrationBuilder.DropIndex(
                name: "IX_Events_RaceId",
                table: "Events");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Events_RaceEdition_Has_Race",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "RaceId",
                table: "Events");

            migrationBuilder.Sql("""UPDATE "Events" SET "EventType" = 'Race' WHERE "EventType" = 'RaceEdition';""");

            migrationBuilder.RenameColumn(
                name: "RaceEditionId",
                table: "RaceDistances",
                newName: "RaceId");

            migrationBuilder.RenameIndex(
                name: "IX_RaceDistances_RaceEditionId",
                table: "RaceDistances",
                newName: "IX_RaceDistances_RaceId");

            migrationBuilder.RenameColumn(
                name: "RaceEditionId",
                table: "RaceCategoryLinks",
                newName: "RaceId");

            migrationBuilder.AddForeignKey(
                name: "FK_RaceCategoryLinks_Events_RaceId",
                table: "RaceCategoryLinks",
                column: "RaceId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RaceDistances_Events_RaceId",
                table: "RaceDistances",
                column: "RaceId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
