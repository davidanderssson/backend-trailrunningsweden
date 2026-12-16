using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRS_Lib.Migrations
{
    /// <inheritdoc />
    public partial class LocalizeEquipmentTexts : Migration
    {
        // The existing texts become the Swedish values: "Speedgoat 6" -> {"Sv": "Speedgoat 6"}
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Equipment"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name"),
                    ALTER COLUMN "ShortDescriptionMarkdown" TYPE jsonb
                        USING CASE WHEN "ShortDescriptionMarkdown" IS NULL THEN NULL ELSE jsonb_build_object('Sv', "ShortDescriptionMarkdown") END,
                    ALTER COLUMN "DescriptionMarkdown" TYPE jsonb
                        USING CASE WHEN "DescriptionMarkdown" IS NULL THEN NULL ELSE jsonb_build_object('Sv', "DescriptionMarkdown") END;
                """);
        }

        // Keeps only the Swedish texts
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Equipment"
                    ALTER COLUMN "Name" TYPE character varying(200) USING left("Name" ->> 'Sv', 200),
                    ALTER COLUMN "ShortDescriptionMarkdown" TYPE text USING "ShortDescriptionMarkdown" ->> 'Sv',
                    ALTER COLUMN "DescriptionMarkdown" TYPE text USING "DescriptionMarkdown" ->> 'Sv';
                """);
        }
    }
}
