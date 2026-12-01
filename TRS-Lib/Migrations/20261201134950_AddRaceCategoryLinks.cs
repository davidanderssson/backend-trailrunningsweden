using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class AddRaceCategoryLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RaceCategoryLinks",
                columns: table => new
                {
                    RaceId = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceCategoryLinks", x => new { x.RaceId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_RaceCategoryLinks_Events_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RaceCategoryLinks_RaceCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "RaceCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RaceCategoryLinks_CategoryId",
                table: "RaceCategoryLinks",
                column: "CategoryId");

            // Keep the categories races already have
            migrationBuilder.Sql("""
                INSERT INTO "RaceCategoryLinks" ("RaceId", "CategoryId")
                SELECT "Id", "CategoryId" FROM "Events" WHERE "CategoryId" IS NOT NULL;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Events_RaceCategories_CategoryId",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_CategoryId",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Events");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Events",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Events_CategoryId",
                table: "Events",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_RaceCategories_CategoryId",
                table: "Events",
                column: "CategoryId",
                principalTable: "RaceCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // A race keeps only one of its categories, the one with the lowest id
            migrationBuilder.Sql("""
                UPDATE "Events" e SET "CategoryId" = (SELECT min(l."CategoryId") FROM "RaceCategoryLinks" l WHERE l."RaceId" = e."Id");
                """);

            migrationBuilder.DropTable(
                name: "RaceCategoryLinks");
        }
    }
}
