using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class AddChallenges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Challenges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ScoringMode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RankBasis = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    BestOf = table.Column<int>(type: "integer", nullable: true),
                    ParticipationPoints = table.Column<int>(type: "integer", nullable: true),
                    CompletionTarget = table.Column<int>(type: "integer", nullable: true),
                    Season = table.Column<int>(type: "integer", nullable: true),
                    From = table.Column<DateOnly>(type: "date", nullable: true),
                    To = table.Column<DateOnly>(type: "date", nullable: true),
                    StandingsVersion = table.Column<int>(type: "integer", nullable: false),
                    StandingsCalculatedVersion = table.Column<int>(type: "integer", nullable: false),
                    StandingsUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ParticipantCount = table.Column<int>(type: "integer", nullable: false),
                    CompletedCount = table.Column<int>(type: "integer", nullable: false),
                    DescriptionMarkdown = table.Column<string>(type: "jsonb", nullable: true),
                    Name = table.Column<string>(type: "jsonb", nullable: false),
                    Slug = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Challenges", x => x.Id);
                    table.CheckConstraint("CK_Challenges_From_To", "\"From\" IS NULL OR \"To\" IS NULL OR \"From\" <= \"To\"");
                    table.CheckConstraint("CK_Challenges_Points_Settings", "\"ScoringMode\" = 'Points' OR (\"RankBasis\" IS NULL AND \"BestOf\" IS NULL AND \"ParticipationPoints\" IS NULL)");
                });

            migrationBuilder.CreateTable(
                name: "ChallengeAgeCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChallengeId = table.Column<int>(type: "integer", nullable: false),
                    Gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    MinAge = table.Column<int>(type: "integer", nullable: true),
                    MaxAge = table.Column<int>(type: "integer", nullable: true),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallengeAgeCategories", x => x.Id);
                    table.CheckConstraint("CK_ChallengeAgeCategories_Ages", "\"MinAge\" IS NULL OR \"MaxAge\" IS NULL OR \"MinAge\" <= \"MaxAge\"");
                    table.ForeignKey(
                        name: "FK_ChallengeAgeCategories_Challenges_ChallengeId",
                        column: x => x.ChallengeId,
                        principalTable: "Challenges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChallengeElements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChallengeId = table.Column<int>(type: "integer", nullable: false),
                    RaceId = table.Column<int>(type: "integer", nullable: true),
                    RaceEditionId = table.Column<int>(type: "integer", nullable: true),
                    RaceDistanceId = table.Column<int>(type: "integer", nullable: true),
                    ProvinceId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallengeElements", x => x.Id);
                    table.CheckConstraint("CK_ChallengeElements_One_Target", "num_nonnulls(\"RaceId\", \"RaceEditionId\", \"RaceDistanceId\", \"ProvinceId\") = 1");
                    table.ForeignKey(
                        name: "FK_ChallengeElements_Challenges_ChallengeId",
                        column: x => x.ChallengeId,
                        principalTable: "Challenges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChallengeElements_Events_RaceEditionId",
                        column: x => x.RaceEditionId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChallengeElements_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChallengeElements_RaceDistances_RaceDistanceId",
                        column: x => x.RaceDistanceId,
                        principalTable: "RaceDistances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChallengeElements_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChallengeParticipants",
                columns: table => new
                {
                    ChallengeId = table.Column<int>(type: "integer", nullable: false),
                    ParticipantId = table.Column<int>(type: "integer", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    OverallRanking = table.Column<int>(type: "integer", nullable: false),
                    Completed = table.Column<bool>(type: "boolean", nullable: false),
                    CompletedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    ResultCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallengeParticipants", x => new { x.ChallengeId, x.ParticipantId });
                    table.ForeignKey(
                        name: "FK_ChallengeParticipants_Challenges_ChallengeId",
                        column: x => x.ChallengeId,
                        principalTable: "Challenges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChallengeParticipants_Participants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChallengePointsScale",
                columns: table => new
                {
                    ChallengeId = table.Column<int>(type: "integer", nullable: false),
                    Rank = table.Column<int>(type: "integer", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallengePointsScale", x => new { x.ChallengeId, x.Rank });
                    table.CheckConstraint("CK_ChallengePointsScale_Points_Not_Negative", "\"Points\" >= 0");
                    table.CheckConstraint("CK_ChallengePointsScale_Rank_Positive", "\"Rank\" > 0");
                    table.ForeignKey(
                        name: "FK_ChallengePointsScale_Challenges_ChallengeId",
                        column: x => x.ChallengeId,
                        principalTable: "Challenges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChallengeAgeCategoryRankings",
                columns: table => new
                {
                    ChallengeAgeCategoryId = table.Column<int>(type: "integer", nullable: false),
                    ParticipantId = table.Column<int>(type: "integer", nullable: false),
                    ChallengeId = table.Column<int>(type: "integer", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    Ranking = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallengeAgeCategoryRankings", x => new { x.ChallengeAgeCategoryId, x.ParticipantId });
                    table.ForeignKey(
                        name: "FK_ChallengeAgeCategoryRankings_ChallengeAgeCategories_Challen~",
                        column: x => x.ChallengeAgeCategoryId,
                        principalTable: "ChallengeAgeCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChallengeAgeCategoryRankings_ChallengeParticipants_Challeng~",
                        columns: x => new { x.ChallengeId, x.ParticipantId },
                        principalTable: "ChallengeParticipants",
                        principalColumns: new[] { "ChallengeId", "ParticipantId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChallengeParticipantElements",
                columns: table => new
                {
                    ChallengeId = table.Column<int>(type: "integer", nullable: false),
                    ParticipantId = table.Column<int>(type: "integer", nullable: false),
                    ChallengeElementId = table.Column<int>(type: "integer", nullable: false),
                    Hits = table.Column<int>(type: "integer", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallengeParticipantElements", x => new { x.ChallengeId, x.ParticipantId, x.ChallengeElementId });
                    table.ForeignKey(
                        name: "FK_ChallengeParticipantElements_ChallengeElements_ChallengeEle~",
                        column: x => x.ChallengeElementId,
                        principalTable: "ChallengeElements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChallengeParticipantElements_ChallengeParticipants_Challeng~",
                        columns: x => new { x.ChallengeId, x.ParticipantId },
                        principalTable: "ChallengeParticipants",
                        principalColumns: new[] { "ChallengeId", "ParticipantId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeAgeCategories_ChallengeId",
                table: "ChallengeAgeCategories",
                column: "ChallengeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeAgeCategoryRankings_ChallengeAgeCategoryId_Ranking",
                table: "ChallengeAgeCategoryRankings",
                columns: new[] { "ChallengeAgeCategoryId", "Ranking" });

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeAgeCategoryRankings_ChallengeId_ParticipantId",
                table: "ChallengeAgeCategoryRankings",
                columns: new[] { "ChallengeId", "ParticipantId" });

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeElements_ChallengeId",
                table: "ChallengeElements",
                column: "ChallengeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeElements_ProvinceId",
                table: "ChallengeElements",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeElements_RaceDistanceId",
                table: "ChallengeElements",
                column: "RaceDistanceId");

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeElements_RaceEditionId",
                table: "ChallengeElements",
                column: "RaceEditionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeElements_RaceId",
                table: "ChallengeElements",
                column: "RaceId");

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeParticipantElements_ChallengeElementId",
                table: "ChallengeParticipantElements",
                column: "ChallengeElementId");

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeParticipants_ChallengeId_OverallRanking",
                table: "ChallengeParticipants",
                columns: new[] { "ChallengeId", "OverallRanking" });

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeParticipants_ParticipantId",
                table: "ChallengeParticipants",
                column: "ParticipantId");

            // EF can't index jsonb values: one unique index per language on the slugs (like the events' slugs)
            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX "IX_Challenges_Slug_Sv" ON "Challenges" (("Slug" ->> 'Sv'));
                CREATE UNIQUE INDEX "IX_Challenges_Slug_En" ON "Challenges" (("Slug" ->> 'En'));
                CREATE UNIQUE INDEX "IX_Challenges_Slug_Da" ON "Challenges" (("Slug" ->> 'Da'));
                CREATE UNIQUE INDEX "IX_Challenges_Slug_No" ON "Challenges" (("Slug" ->> 'No'));
                CREATE UNIQUE INDEX "IX_Challenges_Slug_Fi" ON "Challenges" (("Slug" ->> 'Fi'));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChallengeAgeCategoryRankings");

            migrationBuilder.DropTable(
                name: "ChallengeParticipantElements");

            migrationBuilder.DropTable(
                name: "ChallengePointsScale");

            migrationBuilder.DropTable(
                name: "ChallengeAgeCategories");

            migrationBuilder.DropTable(
                name: "ChallengeElements");

            migrationBuilder.DropTable(
                name: "ChallengeParticipants");

            migrationBuilder.DropTable(
                name: "Challenges");
        }
    }
}
