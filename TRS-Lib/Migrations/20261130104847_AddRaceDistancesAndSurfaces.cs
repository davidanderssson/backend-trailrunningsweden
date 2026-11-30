using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class AddRaceDistancesAndSurfaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Distances",
                table: "Events");

            migrationBuilder.CreateTable(
                name: "RaceDistances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RaceId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DistanceMeters = table.Column<int>(type: "integer", nullable: false),
                    ElevationGainMeters = table.Column<int>(type: "integer", nullable: true),
                    Map = table.Column<string>(type: "jsonb", nullable: true),
                    Surfaces = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceDistances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceDistances_Events_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Surfaces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Surfaces", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Surfaces",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Asfalt" },
                    { 2, "Grus" },
                    { 3, "Stig" },
                    { 4, "Teknisk stig" },
                    { 5, "Fjäll" },
                    { 6, "Myr" },
                    { 7, "Sand" },
                    { 8, "Snö" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RaceDistances_RaceId",
                table: "RaceDistances",
                column: "RaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Surfaces_Name",
                table: "Surfaces",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RaceDistances");

            migrationBuilder.DropTable(
                name: "Surfaces");

            migrationBuilder.AddColumn<string>(
                name: "Distances",
                table: "Events",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
