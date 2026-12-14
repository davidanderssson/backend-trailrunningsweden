using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class AddShoeRatingsAndRaceDistanceShoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "RaceDistances",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Existing distances keep the order they were shown in, which was by id
            migrationBuilder.Sql("""
                UPDATE "RaceDistances" d
                SET "Position" = n."Position"
                FROM (SELECT "Id", row_number() OVER (PARTITION BY "RaceEditionId" ORDER BY "Id") - 1 AS "Position" FROM "RaceDistances") n
                WHERE d."Id" = n."Id";
                """);

            migrationBuilder.AddColumn<decimal>(
                name: "Cushioning",
                table: "Equipment",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GeneralWidth",
                table: "Equipment",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "HeelCounterHardness",
                table: "Equipment",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SoleFlexibility",
                table: "Equipment",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ToeBoxWidth",
                table: "Equipment",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RaceDistanceShoes",
                columns: table => new
                {
                    RaceDistanceId = table.Column<int>(type: "integer", nullable: false),
                    ShoeId = table.Column<int>(type: "integer", nullable: false),
                    SurfaceFit = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceDistanceShoes", x => new { x.RaceDistanceId, x.ShoeId });
                    table.CheckConstraint("CK_RaceDistanceShoes_SurfaceFit_0_1", "\"SurfaceFit\" BETWEEN 0 AND 1");
                    table.ForeignKey(
                        name: "FK_RaceDistanceShoes_Equipment_ShoeId",
                        column: x => x.ShoeId,
                        principalTable: "Equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RaceDistanceShoes_RaceDistances_RaceDistanceId",
                        column: x => x.RaceDistanceId,
                        principalTable: "RaceDistances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoeSurfaces",
                columns: table => new
                {
                    ShoeId = table.Column<int>(type: "integer", nullable: false),
                    SurfaceId = table.Column<int>(type: "integer", nullable: false),
                    Suitability = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoeSurfaces", x => new { x.ShoeId, x.SurfaceId });
                    table.CheckConstraint("CK_ShoeSurfaces_Suitability_0_1", "\"Suitability\" BETWEEN 0 AND 1");
                    table.ForeignKey(
                        name: "FK_ShoeSurfaces_Equipment_ShoeId",
                        column: x => x.ShoeId,
                        principalTable: "Equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShoeSurfaces_Surfaces_SurfaceId",
                        column: x => x.SurfaceId,
                        principalTable: "Surfaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Equipment_Cushioning_0_1",
                table: "Equipment",
                sql: "\"Cushioning\" BETWEEN 0 AND 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Equipment_GeneralWidth_0_1",
                table: "Equipment",
                sql: "\"GeneralWidth\" BETWEEN 0 AND 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Equipment_HeelCounterHardness_0_1",
                table: "Equipment",
                sql: "\"HeelCounterHardness\" BETWEEN 0 AND 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Equipment_SoleFlexibility_0_1",
                table: "Equipment",
                sql: "\"SoleFlexibility\" BETWEEN 0 AND 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Equipment_ToeBoxWidth_0_1",
                table: "Equipment",
                sql: "\"ToeBoxWidth\" BETWEEN 0 AND 1");

            migrationBuilder.CreateIndex(
                name: "IX_RaceDistanceShoes_ShoeId",
                table: "RaceDistanceShoes",
                column: "ShoeId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoeSurfaces_SurfaceId",
                table: "ShoeSurfaces",
                column: "SurfaceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RaceDistanceShoes");

            migrationBuilder.DropTable(
                name: "ShoeSurfaces");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Equipment_Cushioning_0_1",
                table: "Equipment");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Equipment_GeneralWidth_0_1",
                table: "Equipment");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Equipment_HeelCounterHardness_0_1",
                table: "Equipment");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Equipment_SoleFlexibility_0_1",
                table: "Equipment");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Equipment_ToeBoxWidth_0_1",
                table: "Equipment");

            migrationBuilder.DropColumn(
                name: "Position",
                table: "RaceDistances");

            migrationBuilder.DropColumn(
                name: "Cushioning",
                table: "Equipment");

            migrationBuilder.DropColumn(
                name: "GeneralWidth",
                table: "Equipment");

            migrationBuilder.DropColumn(
                name: "HeelCounterHardness",
                table: "Equipment");

            migrationBuilder.DropColumn(
                name: "SoleFlexibility",
                table: "Equipment");

            migrationBuilder.DropColumn(
                name: "ToeBoxWidth",
                table: "Equipment");
        }
    }
}
