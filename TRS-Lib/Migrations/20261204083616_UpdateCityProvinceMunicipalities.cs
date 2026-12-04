using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCityProvinceMunicipalities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The links of the city provinces' municipalities, and of the city provinces themselves, become exactly
            // these: each municipality's main province, its city province and the landskap it lies in. Written as SQL
            // rather than InsertData so it also works if links were changed through the API.
            migrationBuilder.Sql("""
                CREATE TEMP TABLE "DesiredLinks" ("MunicipalityId" integer, "ProvinceId" integer) ON COMMIT DROP;
                INSERT INTO "DesiredLinks" VALUES
                    (1, 15),
                    (1, 27),
                    (2, 15),
                    (2, 27),
                    (3, 15),
                    (3, 27),
                    (4, 14),
                    (4, 15),
                    (4, 27),
                    (5, 15),
                    (5, 27),
                    (6, 15),
                    (6, 27),
                    (7, 14),
                    (7, 27),
                    (8, 14),
                    (8, 27),
                    (9, 14),
                    (9, 27),
                    (10, 14),
                    (10, 27),
                    (11, 14),
                    (11, 27),
                    (12, 15),
                    (12, 27),
                    (13, 14),
                    (13, 27),
                    (14, 15),
                    (14, 27),
                    (15, 15),
                    (15, 27),
                    (16, 15),
                    (16, 27),
                    (17, 14),
                    (17, 15),
                    (17, 27),
                    (18, 14),
                    (18, 27),
                    (19, 14),
                    (19, 15),
                    (19, 27),
                    (20, 15),
                    (20, 27),
                    (21, 15),
                    (21, 27),
                    (22, 15),
                    (22, 27),
                    (23, 15),
                    (23, 27),
                    (24, 15),
                    (24, 27),
                    (25, 15),
                    (25, 27),
                    (26, 14),
                    (26, 27),
                    (134, 3),
                    (134, 26),
                    (135, 8),
                    (135, 26),
                    (136, 8),
                    (136, 26),
                    (137, 9),
                    (137, 26),
                    (138, 9),
                    (138, 26),
                    (139, 9),
                    (139, 26),
                    (146, 8),
                    (146, 26),
                    (147, 8),
                    (147, 26),
                    (157, 8),
                    (157, 9),
                    (157, 26),
                    (165, 8),
                    (165, 9),
                    (165, 26),
                    (166, 3),
                    (166, 8),
                    (166, 26),
                    (167, 9),
                    (167, 26),
                    (173, 8),
                    (173, 26);

                DELETE FROM "MunicipalityProvinces" l
                WHERE (l."MunicipalityId" IN (SELECT "MunicipalityId" FROM "DesiredLinks") OR l."ProvinceId" IN (26, 27))
                  AND NOT EXISTS (SELECT 1 FROM "DesiredLinks" d WHERE d."MunicipalityId" = l."MunicipalityId" AND d."ProvinceId" = l."ProvinceId");

                INSERT INTO "MunicipalityProvinces" ("MunicipalityId", "ProvinceId")
                SELECT "MunicipalityId", "ProvinceId" FROM "DesiredLinks"
                ON CONFLICT DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 4, 14 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 13, 27 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 17, 14 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 18, 27 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 19, 15 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 24, 27 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 25, 27 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 26, 27 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 138, 26 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 139, 26 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 157, 9 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 157, 26 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 165, 9 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 166, 3 });

            migrationBuilder.DeleteData(
                table: "MunicipalityProvinces",
                keyColumns: new[] { "MunicipalityId", "ProvinceId" },
                keyValues: new object[] { 173, 26 });
        }
    }
}
