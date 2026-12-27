using Microsoft.EntityFrameworkCore;
using TRS_Lib.Models;

namespace TRS_Lib.Data;

public class TrsDbContext(DbContextOptions<TrsDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<OneTimePassword> OneTimePasswords => Set<OneTimePassword>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Province> Provinces => Set<Province>();
    public DbSet<Municipality> Municipalities => Set<Municipality>();
    public DbSet<MunicipalityProvince> MunicipalityProvinces => Set<MunicipalityProvince>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Race> Races => Set<Race>();
    public DbSet<RaceEdition> RaceEditions => Set<RaceEdition>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<RaceDistance> RaceDistances => Set<RaceDistance>();
    public DbSet<Surface> Surfaces => Set<Surface>();
    public DbSet<RaceCategory> RaceCategories => Set<RaceCategory>();
    public DbSet<RaceCategoryLink> RaceCategoryLinks => Set<RaceCategoryLink>();
    public DbSet<FavouriteEvent> FavouriteEvents => Set<FavouriteEvent>();
    public DbSet<UploadedMedia> UploadedMedia => Set<UploadedMedia>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Shoe> Shoes => Set<Shoe>();
    public DbSet<ShoeSurface> ShoeSurfaces => Set<ShoeSurface>();
    public DbSet<RaceDistanceShoe> RaceDistanceShoes => Set<RaceDistanceShoe>();
    public DbSet<RaceResult> RaceResults => Set<RaceResult>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<Challenge> Challenges => Set<Challenge>();
    public DbSet<ChallengeElement> ChallengeElements => Set<ChallengeElement>();
    public DbSet<ChallengePointsScaleRow> ChallengePointsScale => Set<ChallengePointsScaleRow>();
    public DbSet<ChallengeAgeCategory> ChallengeAgeCategories => Set<ChallengeAgeCategory>();
    public DbSet<ChallengeParticipant> ChallengeParticipants => Set<ChallengeParticipant>();
    public DbSet<ChallengeParticipantElement> ChallengeParticipantElements => Set<ChallengeParticipantElement>();
    public DbSet<ChallengeAgeCategoryRanking> ChallengeAgeCategoryRankings => Set<ChallengeAgeCategoryRanking>();

    // Makes every challenge's standings stale, so the background job calculates them again. Called after (or in the
    // same transaction as) anything that can change standings: results, race editions and their distances.
    public Task MarkChallengeStandingsStaleAsync(CancellationToken cancellationToken = default)
    {
        return Challenges.ExecuteUpdateAsync(s => s.SetProperty(c => c.StandingsVersion, c => c.StandingsVersion + 1), cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.HasKey(u => u.Id);
            user.Property(u => u.FirstName).HasMaxLength(100);
            user.Property(u => u.LastName).HasMaxLength(100);
            user.Property(u => u.Email).HasMaxLength(320);
            user.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<OneTimePassword>(otp =>
        {
            otp.HasKey(o => o.Id);
            otp.Property(o => o.CodeHash).HasMaxLength(100);
            otp.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            otp.HasIndex(o => o.UserId);
        });

        modelBuilder.Entity<RefreshToken>(token =>
        {
            token.HasKey(r => r.Id);
            token.Property(r => r.TokenHash).HasMaxLength(64);
            token.HasIndex(r => r.TokenHash).IsUnique();
            token.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            token.HasIndex(r => r.UserId);
        });

        modelBuilder.Entity<Organization>(organization =>
        {
            organization.HasKey(o => o.Id);
            organization.Property(o => o.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<OrganizationMember>(member =>
        {
            member.HasKey(m => new { m.OrganizationId, m.UserId });
            member.HasOne(m => m.Organization)
                .WithMany()
                .HasForeignKey(m => m.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
            member.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            member.HasIndex(m => m.UserId);
            // Stored as text ("Requested", "Owner", ...) so the data is readable and enum reordering can't corrupt it
            member.Property(m => m.Status).HasConversion<string>().HasMaxLength(20);
            member.Property(m => m.MemberType).HasConversion<string>().HasMaxLength(20);
        });

        // All event types share the Events table; EventType says which type a row is
        modelBuilder.Entity<Event>(eventEntity =>
        {
            eventEntity.ToTable("Events", table =>
            {
                table.HasCheckConstraint("CK_Events_EndAt_After_StartAt", "\"EndAt\" IS NULL OR \"EndAt\" >= \"StartAt\"");
                // RaceId is nullable because other event types share the table, but every race edition has one
                table.HasCheckConstraint("CK_Events_RaceEdition_Has_Race", "\"EventType\" <> 'RaceEdition' OR \"RaceId\" IS NOT NULL");
            });
            eventEntity.HasKey(e => e.Id);
            eventEntity.HasDiscriminator<EventType>("EventType")
                .HasValue<RaceEdition>(EventType.RaceEdition)
                .HasValue<Trip>(EventType.Trip);
            eventEntity.Property("EventType").HasConversion<string>().HasMaxLength(50);
            // Texts per language are stored as jsonb. The slugs' unique indexes (one per language, on the
            // jsonb values) are created in the LocalizeTexts migration, since EF can't index jsonb properties.
            eventEntity.ComplexProperty(e => e.Name, text => text.ToJson());
            eventEntity.ComplexProperty(e => e.Slug, text => text.ToJson());
            eventEntity.ComplexProperty(e => e.Location, text => text.ToJson());
            eventEntity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
            eventEntity.HasIndex(e => e.StartAt);
            // An organization with events can't be deleted until its events are removed
            eventEntity.HasOne(e => e.Organization)
                .WithMany()
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
            eventEntity.HasIndex(e => e.OrganizationId);
            eventEntity.HasOne(e => e.Country)
                .WithMany()
                .HasForeignKey(e => e.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
            eventEntity.HasOne(e => e.Province)
                .WithMany()
                .HasForeignKey(e => e.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);
            eventEntity.HasOne(e => e.Municipality)
                .WithMany()
                .HasForeignKey(e => e.MunicipalityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Race>(race =>
        {
            race.HasKey(r => r.Id);
            race.ComplexProperty(r => r.Name, text => text.ToJson());
        });

        modelBuilder.Entity<RaceEdition>(edition =>
        {
            // Every edition belongs to a race. The column is nullable in the database because other event types
            // share the table. A race with editions can't be deleted until its editions are removed.
            edition.HasOne(e => e.Race)
                .WithMany(r => r.Editions)
                .HasForeignKey(e => e.RaceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            edition.HasIndex(e => e.RaceId);
            edition.Property(e => e.InformationUrl).HasMaxLength(2048);
            edition.Property(e => e.RegistrationUrl).HasMaxLength(2048);
            edition.ComplexProperty(e => e.DescriptionMarkdown, text => text.ToJson());
        });

        // Removed together with the edition. A category in use can't be deleted until no edition uses it
        modelBuilder.Entity<RaceCategoryLink>(link =>
        {
            link.HasKey(l => new { l.RaceEditionId, l.CategoryId });
            link.HasOne(l => l.RaceEdition)
                .WithMany(e => e.CategoryLinks)
                .HasForeignKey(l => l.RaceEditionId)
                .OnDelete(DeleteBehavior.Cascade);
            link.HasOne(l => l.Category)
                .WithMany()
                .HasForeignKey(l => l.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            link.HasIndex(l => l.CategoryId);
        });

        // Removed together with the user or the event
        modelBuilder.Entity<FavouriteEvent>(favourite =>
        {
            favourite.HasKey(f => new { f.UserId, f.EventId });
            favourite.HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            favourite.HasOne(f => f.Event)
                .WithMany()
                .HasForeignKey(f => f.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            favourite.HasIndex(f => f.EventId);
        });

        // Removed together with the organization; kept when the uploader is deleted
        modelBuilder.Entity<UploadedMedia>(media =>
        {
            media.HasKey(m => m.Id);
            media.HasOne(m => m.Organization)
                .WithMany()
                .HasForeignKey(m => m.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
            media.HasIndex(m => m.OrganizationId);
            media.HasOne(m => m.UploadedBy)
                .WithMany()
                .HasForeignKey(m => m.UploadedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
            media.HasIndex(m => m.UploadedByUserId);
            media.Property(m => m.MediaType).HasConversion<string>().HasMaxLength(20);
            media.Property(m => m.MediaUrl).HasMaxLength(2048);
        });

        modelBuilder.Entity<Brand>(brand =>
        {
            brand.HasKey(b => b.Id);
            // Unique on the Swedish name: the index is created in the LocalizeTexts migration, since EF can't index jsonb properties
            brand.ComplexProperty(b => b.Name, text => text.ToJson());
            brand.Property(b => b.Url).HasMaxLength(2048);
            brand.Property(b => b.LogoUrl).HasMaxLength(2048);
        });

        // All equipment types share the Equipment table; EquipmentType says which type a row is
        modelBuilder.Entity<Equipment>(equipment =>
        {
            // The shoe ratings are null for other equipment, which passes the checks
            equipment.ToTable("Equipment", table =>
            {
                table.HasCheckConstraint("CK_Equipment_GeneralWidth_0_1", "\"GeneralWidth\" BETWEEN 0 AND 1");
                table.HasCheckConstraint("CK_Equipment_Cushioning_0_1", "\"Cushioning\" BETWEEN 0 AND 1");
                table.HasCheckConstraint("CK_Equipment_SoleFlexibility_0_1", "\"SoleFlexibility\" BETWEEN 0 AND 1");
                table.HasCheckConstraint("CK_Equipment_HeelCounterHardness_0_1", "\"HeelCounterHardness\" BETWEEN 0 AND 1");
                table.HasCheckConstraint("CK_Equipment_ToeBoxWidth_0_1", "\"ToeBoxWidth\" BETWEEN 0 AND 1");
            });
            equipment.HasKey(e => e.Id);
            equipment.HasDiscriminator<EquipmentType>("EquipmentType")
                .HasValue<Shoe>(EquipmentType.Shoe);
            equipment.Property("EquipmentType").HasConversion<string>().HasMaxLength(50);
            // Texts per language are stored as jsonb ({"Sv": "...", "En": ...})
            equipment.ComplexProperty(e => e.Name, name => name.ToJson());
            equipment.ComplexProperty(e => e.ShortDescriptionMarkdown, text => text.ToJson());
            equipment.ComplexProperty(e => e.DescriptionMarkdown, text => text.ToJson());
            equipment.Property(e => e.Slug).HasMaxLength(200);
            equipment.HasIndex(e => e.Slug).IsUnique();
            // Up to 99 999.99
            equipment.Property(e => e.Price).HasPrecision(7, 2);
            equipment.Property(e => e.ImageUrl).HasMaxLength(2048);
            // A brand with equipment can't be deleted until its equipment is removed
            equipment.HasOne(e => e.Brand)
                .WithMany()
                .HasForeignKey(e => e.BrandId)
                .OnDelete(DeleteBehavior.Restrict);
            equipment.HasIndex(e => e.BrandId);
        });

        modelBuilder.Entity<Shoe>(shoe =>
        {
            // 0 to 1 with up to four decimals
            shoe.Property(s => s.GeneralWidth).HasPrecision(5, 4);
            shoe.Property(s => s.Cushioning).HasPrecision(5, 4);
            shoe.Property(s => s.SoleFlexibility).HasPrecision(5, 4);
            shoe.Property(s => s.HeelCounterHardness).HasPrecision(5, 4);
            shoe.Property(s => s.ToeBoxWidth).HasPrecision(5, 4);
        });

        // Removed together with the shoe. A surface that a shoe is rated for can't be deleted
        modelBuilder.Entity<ShoeSurface>(link =>
        {
            link.ToTable("ShoeSurfaces", table =>
                table.HasCheckConstraint("CK_ShoeSurfaces_Suitability_0_1", "\"Suitability\" BETWEEN 0 AND 1"));
            link.HasKey(l => new { l.ShoeId, l.SurfaceId });
            link.HasOne(l => l.Shoe)
                .WithMany(s => s.Surfaces)
                .HasForeignKey(l => l.ShoeId)
                .OnDelete(DeleteBehavior.Cascade);
            link.HasOne(l => l.Surface)
                .WithMany()
                .HasForeignKey(l => l.SurfaceId)
                .OnDelete(DeleteBehavior.Restrict);
            link.HasIndex(l => l.SurfaceId);
            link.Property(l => l.Suitability).HasPrecision(5, 4);
        });

        // Removed together with the race distance or the shoe
        modelBuilder.Entity<RaceDistanceShoe>(link =>
        {
            link.ToTable("RaceDistanceShoes", table =>
                table.HasCheckConstraint("CK_RaceDistanceShoes_SurfaceFit_0_1", "\"SurfaceFit\" BETWEEN 0 AND 1"));
            link.HasKey(l => new { l.RaceDistanceId, l.ShoeId });
            link.HasOne(l => l.RaceDistance)
                .WithMany(d => d.Shoes)
                .HasForeignKey(l => l.RaceDistanceId)
                .OnDelete(DeleteBehavior.Cascade);
            link.HasOne(l => l.Shoe)
                .WithMany(s => s.DistanceLinks)
                .HasForeignKey(l => l.ShoeId)
                .OnDelete(DeleteBehavior.Cascade);
            link.HasIndex(l => l.ShoeId);
            link.Property(l => l.SurfaceFit).HasPrecision(5, 4);
        });

        modelBuilder.Entity<RaceCategory>(category =>
        {
            category.HasKey(c => c.Id);
            // Unique on the Swedish name: the index is created in the LocalizeTexts migration, since EF can't index jsonb properties
            category.ComplexProperty(c => c.Name, text => text.ToJson());
        });

        modelBuilder.Entity<RaceDistance>(distance =>
        {
            distance.HasKey(d => d.Id);
            distance.ComplexProperty(d => d.Name, text => text.ToJson());
            distance.HasOne(d => d.RaceEdition)
                .WithMany(e => e.Distances)
                .HasForeignKey(d => d.RaceEditionId)
                .OnDelete(DeleteBehavior.Cascade);
            distance.HasIndex(d => d.RaceEditionId);
            distance.ComplexCollection(d => d.Surfaces, surfaces => surfaces.ToJson());
            distance.ComplexProperty(d => d.Map, map => map.ToJson());
        });

        // Removed together with the edition. A distance with results can't be removed: NoAction is checked at the end of
        // the statement, so deleting the whole edition (which also removes its distances) still works.
        modelBuilder.Entity<RaceResult>(result =>
        {
            result.ToTable("RaceResults", table =>
            {
                table.HasCheckConstraint("CK_RaceResults_OverallRanking_Positive", "\"OverallRanking\" > 0");
                table.HasCheckConstraint("CK_RaceResults_GenderRanking_Positive", "\"GenderRanking\" > 0");
            });
            result.HasKey(r => r.Id);
            result.HasOne(r => r.RaceEdition)
                .WithMany()
                .HasForeignKey(r => r.RaceEditionId)
                .OnDelete(DeleteBehavior.Cascade);
            result.HasOne(r => r.RaceDistance)
                .WithMany()
                .HasForeignKey(r => r.RaceDistanceId)
                .OnDelete(DeleteBehavior.NoAction);
            // A participant with results can't be deleted
            result.HasOne(r => r.Participant)
                .WithMany(p => p.Results)
                .HasForeignKey(r => r.ParticipantId)
                .OnDelete(DeleteBehavior.Restrict);
            result.HasIndex(r => r.ParticipantId);
            result.HasIndex(r => r.RaceEditionId);
            result.HasIndex(r => new { r.RaceDistanceId, r.OverallRanking });
            result.Property(r => r.FirstName).HasMaxLength(100);
            result.Property(r => r.LastName).HasMaxLength(100);
            result.Property(r => r.NormalizedFirstName).HasMaxLength(200);
            result.Property(r => r.NormalizedLastName).HasMaxLength(200);
            result.Property(r => r.Gender).HasConversion<string>().HasMaxLength(20);
            result.Property(r => r.Nationality).HasMaxLength(3);
            result.Property(r => r.BibNumber).HasMaxLength(20);
            result.Property(r => r.City).HasMaxLength(100);
            result.Property(r => r.Team).HasMaxLength(200);
            result.Property(r => r.Club).HasMaxLength(200);
        });

        // RaceResultRepository inserts participants with SQL (ON CONFLICT on this unique index), so keep it in step
        modelBuilder.Entity<Participant>(participant =>
        {
            participant.HasKey(p => p.Id);
            participant.Property(p => p.FirstName).HasMaxLength(100);
            participant.Property(p => p.LastName).HasMaxLength(100);
            participant.Property(p => p.Gender).HasConversion<string>().HasMaxLength(20);
            // Normalizing can make a name longer ("æ" -> "ae")
            participant.Property(p => p.NormalizedFirstName).HasMaxLength(200);
            participant.Property(p => p.NormalizedLastName).HasMaxLength(200);
            participant.HasIndex(p => new { p.NormalizedLastName, p.NormalizedFirstName, p.Birthdate })
                .IsUnique()
                .HasDatabaseName("IX_Participants_NormalizedNames_Birthdate");
        });

        // The slugs' unique indexes (one per language, on the jsonb values) are created in the AddChallenges migration
        modelBuilder.Entity<Challenge>(challenge =>
        {
            challenge.ToTable("Challenges", table =>
            {
                table.HasCheckConstraint("CK_Challenges_From_To", "\"From\" IS NULL OR \"To\" IS NULL OR \"From\" <= \"To\"");
                table.HasCheckConstraint("CK_Challenges_Points_Settings",
                    "\"ScoringMode\" = 'Points' OR (\"RankBasis\" IS NULL AND \"BestOf\" IS NULL AND \"ParticipationPoints\" IS NULL)");
            });
            challenge.HasKey(c => c.Id);
            challenge.ComplexProperty(c => c.Name, text => text.ToJson());
            challenge.ComplexProperty(c => c.Slug, text => text.ToJson());
            challenge.ComplexProperty(c => c.DescriptionMarkdown, text => text.ToJson());
            challenge.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            challenge.Property(c => c.ScoringMode).HasConversion<string>().HasMaxLength(20);
            challenge.Property(c => c.RankBasis).HasConversion<string>().HasMaxLength(20);
        });

        // Exactly one target per element. Races, editions, distances and provinces used by a challenge can't be deleted.
        modelBuilder.Entity<ChallengeElement>(element =>
        {
            element.ToTable("ChallengeElements", table => table.HasCheckConstraint("CK_ChallengeElements_One_Target",
                "num_nonnulls(\"RaceId\", \"RaceEditionId\", \"RaceDistanceId\", \"ProvinceId\") = 1"));
            element.HasKey(e => e.Id);
            element.HasOne(e => e.Challenge).WithMany(c => c.Elements).HasForeignKey(e => e.ChallengeId).OnDelete(DeleteBehavior.Cascade);
            element.HasOne(e => e.Race).WithMany().HasForeignKey(e => e.RaceId).OnDelete(DeleteBehavior.Restrict);
            element.HasOne(e => e.RaceEdition).WithMany().HasForeignKey(e => e.RaceEditionId).OnDelete(DeleteBehavior.Restrict);
            element.HasOne(e => e.RaceDistance).WithMany().HasForeignKey(e => e.RaceDistanceId).OnDelete(DeleteBehavior.Restrict);
            element.HasOne(e => e.Province).WithMany().HasForeignKey(e => e.ProvinceId).OnDelete(DeleteBehavior.Restrict);
            element.HasIndex(e => e.ChallengeId);
            element.HasIndex(e => e.RaceId);
            element.HasIndex(e => e.RaceEditionId);
            element.HasIndex(e => e.RaceDistanceId);
            element.HasIndex(e => e.ProvinceId);
        });

        modelBuilder.Entity<ChallengePointsScaleRow>(row =>
        {
            row.ToTable("ChallengePointsScale", table =>
            {
                table.HasCheckConstraint("CK_ChallengePointsScale_Rank_Positive", "\"Rank\" > 0");
                table.HasCheckConstraint("CK_ChallengePointsScale_Points_Not_Negative", "\"Points\" >= 0");
            });
            row.HasKey(r => new { r.ChallengeId, r.Rank });
            row.HasOne(r => r.Challenge).WithMany(c => c.PointsScale).HasForeignKey(r => r.ChallengeId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ChallengeAgeCategory>(category =>
        {
            category.ToTable("ChallengeAgeCategories", table => table.HasCheckConstraint("CK_ChallengeAgeCategories_Ages",
                "\"MinAge\" IS NULL OR \"MaxAge\" IS NULL OR \"MinAge\" <= \"MaxAge\""));
            category.HasKey(c => c.Id);
            category.HasOne(c => c.Challenge).WithMany(c => c.AgeCategories).HasForeignKey(c => c.ChallengeId).OnDelete(DeleteBehavior.Cascade);
            category.HasIndex(c => c.ChallengeId);
            category.ComplexProperty(c => c.Name, text => text.ToJson());
            category.Property(c => c.Gender).HasConversion<string>().HasMaxLength(20);
        });

        // The standings: removed together with the challenge or the participant, and replaced on every calculation
        modelBuilder.Entity<ChallengeParticipant>(standing =>
        {
            standing.HasKey(s => new { s.ChallengeId, s.ParticipantId });
            standing.HasOne(s => s.Challenge).WithMany().HasForeignKey(s => s.ChallengeId).OnDelete(DeleteBehavior.Cascade);
            standing.HasOne(s => s.Participant).WithMany().HasForeignKey(s => s.ParticipantId).OnDelete(DeleteBehavior.Cascade);
            standing.HasIndex(s => s.ParticipantId);
            standing.HasIndex(s => new { s.ChallengeId, s.OverallRanking });
        });

        modelBuilder.Entity<ChallengeParticipantElement>(progress =>
        {
            progress.HasKey(p => new { p.ChallengeId, p.ParticipantId, p.ChallengeElementId });
            progress.HasOne(p => p.ChallengeParticipant).WithMany(s => s.Elements)
                .HasForeignKey(p => new { p.ChallengeId, p.ParticipantId }).OnDelete(DeleteBehavior.Cascade);
            progress.HasOne(p => p.ChallengeElement).WithMany().HasForeignKey(p => p.ChallengeElementId).OnDelete(DeleteBehavior.Cascade);
            progress.HasIndex(p => p.ChallengeElementId);
        });

        modelBuilder.Entity<ChallengeAgeCategoryRanking>(ranking =>
        {
            ranking.HasKey(r => new { r.ChallengeAgeCategoryId, r.ParticipantId });
            ranking.HasOne(r => r.ChallengeAgeCategory).WithMany().HasForeignKey(r => r.ChallengeAgeCategoryId).OnDelete(DeleteBehavior.Cascade);
            ranking.HasOne(r => r.ChallengeParticipant).WithMany(s => s.AgeCategoryRankings)
                .HasForeignKey(r => new { r.ChallengeId, r.ParticipantId }).OnDelete(DeleteBehavior.Cascade);
            ranking.HasIndex(r => new { r.ChallengeAgeCategoryId, r.Ranking });
            ranking.HasIndex(r => new { r.ChallengeId, r.ParticipantId });
        });

        modelBuilder.Entity<Surface>(surface =>
        {
            surface.HasKey(s => s.Id);
            // Unique on the Swedish name: the index is created in the LocalizeTexts migration, since EF can't index jsonb properties
            surface.ComplexProperty(s => s.Name, text => text.ToJson());
        });

        modelBuilder.Entity<Trip>(trip =>
        {
            // Up to 99 999.99
            trip.Property(t => t.Price).HasPrecision(7, 2);
        });

        // Geography is reference data, so deletes are restricted rather than cascading. The starting data (countries,
        // Swedish provinces and municipalities, surfaces and race categories) was inserted by earlier migrations;
        // EF can't seed rows with jsonb texts (LocalizedText), so it is no longer seeded here.
        modelBuilder.Entity<Country>(country =>
        {
            country.HasKey(c => c.Id);
            // Unique on the Swedish name: the index is created in the LocalizeTexts migration, since EF can't index jsonb properties
            country.ComplexProperty(c => c.Name, text => text.ToJson());
        });

        modelBuilder.Entity<Province>(province =>
        {
            province.HasKey(p => p.Id);
            // Unique on country and Swedish name: the index is created in the LocalizeTexts migration
            province.ComplexProperty(p => p.Name, text => text.ToJson());
            province.HasOne(p => p.Country)
                .WithMany()
                .HasForeignKey(p => p.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
            province.HasIndex(p => p.CountryId);
        });

        modelBuilder.Entity<Municipality>(municipality =>
        {
            municipality.HasKey(m => m.Id);
            // Unique on main province and Swedish name: the index is created in the LocalizeTexts migration
            municipality.ComplexProperty(m => m.Name, text => text.ToJson());
            municipality.HasOne(m => m.Province)
                .WithMany()
                .HasForeignKey(m => m.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);
            municipality.HasOne(m => m.Country)
                .WithMany()
                .HasForeignKey(m => m.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
            municipality.HasIndex(m => m.ProvinceId);
            municipality.HasIndex(m => m.CountryId);
        });

        modelBuilder.Entity<MunicipalityProvince>(link =>
        {
            link.HasKey(l => new { l.MunicipalityId, l.ProvinceId });
            link.HasOne(l => l.Municipality)
                .WithMany(m => m.ProvinceLinks)
                .HasForeignKey(l => l.MunicipalityId)
                .OnDelete(DeleteBehavior.Cascade);
            link.HasOne(l => l.Province)
                .WithMany()
                .HasForeignKey(l => l.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);
            link.HasIndex(l => l.ProvinceId);
        });
    }
}
