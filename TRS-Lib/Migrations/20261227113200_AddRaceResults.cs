using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class AddRaceResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Participants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NormalizedFirstName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NormalizedLastName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Birthdate = table.Column<DateOnly>(type: "date", nullable: false),
                    Gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RaceResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RaceEditionId = table.Column<int>(type: "integer", nullable: false),
                    RaceDistanceId = table.Column<int>(type: "integer", nullable: false),
                    ParticipantId = table.Column<int>(type: "integer", nullable: false),
                    OverallRanking = table.Column<int>(type: "integer", nullable: false),
                    GenderRanking = table.Column<int>(type: "integer", nullable: false),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NormalizedFirstName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NormalizedLastName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Birthdate = table.Column<DateOnly>(type: "date", nullable: false),
                    Nationality = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    BibNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Team = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Club = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceResults", x => x.Id);
                    table.CheckConstraint("CK_RaceResults_GenderRanking_Positive", "\"GenderRanking\" > 0");
                    table.CheckConstraint("CK_RaceResults_OverallRanking_Positive", "\"OverallRanking\" > 0");
                    table.ForeignKey(
                        name: "FK_RaceResults_Events_RaceEditionId",
                        column: x => x.RaceEditionId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RaceResults_Participants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RaceResults_RaceDistances_RaceDistanceId",
                        column: x => x.RaceDistanceId,
                        principalTable: "RaceDistances",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Participants_NormalizedNames_Birthdate",
                table: "Participants",
                columns: new[] { "NormalizedLastName", "NormalizedFirstName", "Birthdate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RaceResults_ParticipantId",
                table: "RaceResults",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceResults_RaceDistanceId_OverallRanking",
                table: "RaceResults",
                columns: new[] { "RaceDistanceId", "OverallRanking" });

            migrationBuilder.CreateIndex(
                name: "IX_RaceResults_RaceEditionId",
                table: "RaceResults",
                column: "RaceEditionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RaceResults");

            migrationBuilder.DropTable(
                name: "Participants");
        }
    }
}
