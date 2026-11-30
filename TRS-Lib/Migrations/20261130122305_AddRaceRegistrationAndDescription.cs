using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class AddRaceRegistrationAndDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // InformationLink was renamed to InformationUrl in the model
            migrationBuilder.RenameColumn(
                name: "InformationLink",
                table: "Events",
                newName: "InformationUrl");

            migrationBuilder.AddColumn<string>(
                name: "RegistrationUrl",
                table: "Events",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionMarkdown",
                table: "Events",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescriptionMarkdown",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "RegistrationUrl",
                table: "Events");

            migrationBuilder.RenameColumn(
                name: "InformationUrl",
                table: "Events",
                newName: "InformationLink");
        }
    }
}
