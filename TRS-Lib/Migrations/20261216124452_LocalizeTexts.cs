using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRS_Lib.Migrations
{
    // Turns the translatable texts into LocalizedText (jsonb). The existing texts become the Swedish values:
    // "Sverige" -> {"Sv": "Sverige"}. Written by hand: the generated casts fail on plain text, and EF can't seed
    // rows with jsonb texts, so it wanted to delete the seeded geography, surfaces and categories. They stay.
    // EF can't index jsonb values either, so the unique indexes on the Swedish names and on the slugs (one per
    // language) are created here and aren't in the model.
    /// <inheritdoc />
    public partial class LocalizeTexts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX "IX_Brands_Name";
                DROP INDEX "IX_Countries_Name";
                DROP INDEX "IX_Surfaces_Name";
                DROP INDEX "IX_RaceCategories_Name";
                DROP INDEX "IX_Provinces_CountryId_Name";
                DROP INDEX "IX_Municipalities_ProvinceId_Name";
                DROP INDEX "IX_Events_Slug";

                ALTER TABLE "Brands"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name");
                ALTER TABLE "Countries"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name");
                ALTER TABLE "Events"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name"),
                    ALTER COLUMN "Slug" TYPE jsonb USING jsonb_build_object('Sv', "Slug"),
                    ALTER COLUMN "Location" TYPE jsonb USING CASE WHEN "Location" IS NULL THEN NULL ELSE jsonb_build_object('Sv', "Location") END,
                    ALTER COLUMN "DescriptionMarkdown" TYPE jsonb USING CASE WHEN "DescriptionMarkdown" IS NULL THEN NULL ELSE jsonb_build_object('Sv', "DescriptionMarkdown") END;
                ALTER TABLE "Municipalities"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name");
                ALTER TABLE "Provinces"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name");
                ALTER TABLE "Races"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name");
                ALTER TABLE "RaceCategories"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name");
                ALTER TABLE "RaceDistances"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name");
                ALTER TABLE "Surfaces"
                    ALTER COLUMN "Name" TYPE jsonb USING jsonb_build_object('Sv', "Name");

                CREATE UNIQUE INDEX "IX_Brands_Name_Sv" ON "Brands" (("Name" ->> 'Sv'));
                CREATE UNIQUE INDEX "IX_Countries_Name_Sv" ON "Countries" (("Name" ->> 'Sv'));
                CREATE UNIQUE INDEX "IX_Surfaces_Name_Sv" ON "Surfaces" (("Name" ->> 'Sv'));
                CREATE UNIQUE INDEX "IX_RaceCategories_Name_Sv" ON "RaceCategories" (("Name" ->> 'Sv'));
                CREATE UNIQUE INDEX "IX_Provinces_CountryId_Name_Sv" ON "Provinces" ("CountryId", ("Name" ->> 'Sv'));
                CREATE UNIQUE INDEX "IX_Municipalities_ProvinceId_Name_Sv" ON "Municipalities" ("ProvinceId", ("Name" ->> 'Sv'));
                CREATE UNIQUE INDEX "IX_Events_Slug_Sv" ON "Events" (("Slug" ->> 'Sv'));
                CREATE UNIQUE INDEX "IX_Events_Slug_En" ON "Events" (("Slug" ->> 'En'));
                CREATE UNIQUE INDEX "IX_Events_Slug_Da" ON "Events" (("Slug" ->> 'Da'));
                CREATE UNIQUE INDEX "IX_Events_Slug_No" ON "Events" (("Slug" ->> 'No'));
                CREATE UNIQUE INDEX "IX_Events_Slug_Fi" ON "Events" (("Slug" ->> 'Fi'));
                CREATE INDEX "IX_Provinces_CountryId" ON "Provinces" ("CountryId");
                CREATE INDEX "IX_Municipalities_ProvinceId" ON "Municipalities" ("ProvinceId");
                """);
        }

        // Keeps only the Swedish texts
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX "IX_Brands_Name_Sv";
                DROP INDEX "IX_Countries_Name_Sv";
                DROP INDEX "IX_Surfaces_Name_Sv";
                DROP INDEX "IX_RaceCategories_Name_Sv";
                DROP INDEX "IX_Provinces_CountryId_Name_Sv";
                DROP INDEX "IX_Municipalities_ProvinceId_Name_Sv";
                DROP INDEX "IX_Events_Slug_Sv";
                DROP INDEX "IX_Events_Slug_En";
                DROP INDEX "IX_Events_Slug_Da";
                DROP INDEX "IX_Events_Slug_No";
                DROP INDEX "IX_Events_Slug_Fi";
                DROP INDEX "IX_Provinces_CountryId";
                DROP INDEX "IX_Municipalities_ProvinceId";

                ALTER TABLE "Brands"
                    ALTER COLUMN "Name" TYPE character varying(100) USING left("Name" ->> 'Sv', 100);
                ALTER TABLE "Countries"
                    ALTER COLUMN "Name" TYPE character varying(100) USING left("Name" ->> 'Sv', 100);
                ALTER TABLE "Events"
                    ALTER COLUMN "Name" TYPE character varying(200) USING left("Name" ->> 'Sv', 200),
                    ALTER COLUMN "Slug" TYPE character varying(200) USING left("Slug" ->> 'Sv', 200),
                    ALTER COLUMN "Location" TYPE character varying(200) USING left("Location" ->> 'Sv', 200),
                    ALTER COLUMN "DescriptionMarkdown" TYPE text USING "DescriptionMarkdown" ->> 'Sv';
                ALTER TABLE "Municipalities"
                    ALTER COLUMN "Name" TYPE character varying(100) USING left("Name" ->> 'Sv', 100);
                ALTER TABLE "Provinces"
                    ALTER COLUMN "Name" TYPE character varying(100) USING left("Name" ->> 'Sv', 100);
                ALTER TABLE "Races"
                    ALTER COLUMN "Name" TYPE character varying(200) USING left("Name" ->> 'Sv', 200);
                ALTER TABLE "RaceCategories"
                    ALTER COLUMN "Name" TYPE character varying(100) USING left("Name" ->> 'Sv', 100);
                ALTER TABLE "RaceDistances"
                    ALTER COLUMN "Name" TYPE character varying(100) USING left("Name" ->> 'Sv', 100);
                ALTER TABLE "Surfaces"
                    ALTER COLUMN "Name" TYPE character varying(100) USING left("Name" ->> 'Sv', 100);

                CREATE UNIQUE INDEX "IX_Brands_Name" ON "Brands" ("Name");
                CREATE UNIQUE INDEX "IX_Countries_Name" ON "Countries" ("Name");
                CREATE UNIQUE INDEX "IX_Surfaces_Name" ON "Surfaces" ("Name");
                CREATE UNIQUE INDEX "IX_RaceCategories_Name" ON "RaceCategories" ("Name");
                CREATE UNIQUE INDEX "IX_Provinces_CountryId_Name" ON "Provinces" ("CountryId", "Name");
                CREATE UNIQUE INDEX "IX_Municipalities_ProvinceId_Name" ON "Municipalities" ("ProvinceId", "Name");
                CREATE UNIQUE INDEX "IX_Events_Slug" ON "Events" ("Slug");
                """);
        }
    }
}
