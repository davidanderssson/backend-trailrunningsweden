using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class AddRaceDistanceDifficulty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Difficulty",
                table: "RaceDistances",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Difficulty",
                table: "RaceDistances");
        }
    }
}
