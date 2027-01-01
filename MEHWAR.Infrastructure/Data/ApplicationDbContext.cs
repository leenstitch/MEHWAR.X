
using MEHWAR.Core.Entities;
using MEHWAR.Core.Entities.Identity;
using MEHWAR.Core.Enums;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace MEHWAR.Infrastructure.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Identity
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // Student
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();

    // Lookups
    public DbSet<City> Cities => Set<City>();
    public DbSet<University> Universities => Set<University>();
    public DbSet<HousingType> HousingTypes => Set<HousingType>();
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<Amenity> Amenities => Set<Amenity>();

    // Housing
    public DbSet<HousingListing> HousingListings => Set<HousingListing>();
    public DbSet<HousingDetails> HousingDetails => Set<HousingDetails>();
    public DbSet<HousingRoom> HousingRooms => Set<HousingRoom>();
    public DbSet<HousingAmenity> HousingAmenities => Set<HousingAmenity>();
    public DbSet<HousingImage> HousingImages => Set<HousingImage>();
    public DbSet<HousingOwnerProfile> HousingOwnerProfiles
    => Set<HousingOwnerProfile>();
    public DbSet<HousingSearchLog> HousingSearchLogs => Set<HousingSearchLog>();
    public DbSet<ProviderProfile> ProviderProfiles
        => Set<ProviderProfile>();
    // Shared Housing
    public DbSet<SharedHousingListing> SharedHousingListings => Set<SharedHousingListing>();

    // Services
    public DbSet<Service> Services => Set<Service>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureIdentity(modelBuilder);
        ConfigureRefreshTokens(modelBuilder);
        ConfigureStudentProfiles(modelBuilder);
        ConfigureLookups(modelBuilder);
        ConfigureHousing(modelBuilder);
        ConfigureSharedHousing(modelBuilder);
        ConfigureServices(modelBuilder);
        ConfigureHousingOwnerProfiles(modelBuilder);
        ConfigureProviderProfiles(modelBuilder);

    }

    // =========================================================
    // Identity
    // =========================================================

    private static void ConfigureIdentity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(u => u.TokenVersion)
                .HasDefaultValue(0);

            entity.Property(u => u.IsActive)
                .HasDefaultValue(true);

            entity.Property(u => u.CreatedAt)
                .IsRequired();

            entity.HasIndex(u => u.NormalizedEmail)
                .IsUnique()
                .HasFilter("[NormalizedEmail] IS NOT NULL");

            entity.HasIndex(u => u.PhoneNumber)
                .IsUnique()
                .HasFilter("[PhoneNumber] IS NOT NULL");
        });
    }

    // =========================================================
    // Refresh Tokens
    // =========================================================

    private static void ConfigureRefreshTokens(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(rt => rt.RefreshTokenId);

            entity.Property(rt => rt.TokenHash)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(rt => rt.CreatedAt)
                .IsRequired();

            entity.Property(rt => rt.ExpiresAt)
                .IsRequired();

            entity.HasIndex(rt => rt.TokenHash)
                .IsUnique();

            entity.HasIndex(rt => rt.UserId);

            entity.HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    // =========================================================
    // Student Profiles
    // =========================================================

    private static void ConfigureStudentProfiles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(sp => sp.UserId);

            entity.Property(sp => sp.UniversityEmail)
                .HasMaxLength(256);

            entity.Property(sp => sp.StudentCardNumber)
                .HasMaxLength(100);

            entity.Property(sp => sp.IsVerified)
                .HasDefaultValue(false);

            entity.HasIndex(sp => sp.UniversityEmail)
                .IsUnique()
                .HasFilter("[UniversityEmail] IS NOT NULL");

            entity.HasIndex(sp => sp.StudentCardNumber)
                .IsUnique()
                .HasFilter("[StudentCardNumber] IS NOT NULL");

            entity.HasOne(sp => sp.User)
                .WithOne(u => u.StudentProfile)
                .HasForeignKey<StudentProfile>(sp => sp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(sp => sp.University)
                .WithMany(u => u.StudentProfiles)
                .HasForeignKey(sp => sp.UniversityId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
    private static void ConfigureHousingOwnerProfiles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HousingOwnerProfile>(entity =>
        {
            entity.HasKey(p => p.UserId);

            entity.HasOne(p => p.User)
                .WithOne(u => u.HousingOwnerProfile)
                .HasForeignKey<HousingOwnerProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.City)
                .WithMany()
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => p.CityId);
        });
    }

    private static void ConfigureProviderProfiles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProviderProfile>(entity =>
        {
            entity.HasKey(p => p.UserId);

            entity.HasOne(p => p.User)
                .WithOne(u => u.ProviderProfile)
                .HasForeignKey<ProviderProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.City)
                .WithMany()
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.ServiceCategory)
                .WithMany()
                .HasForeignKey(p => p.ServiceCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => p.CityId);
            entity.HasIndex(p => p.ServiceCategoryId);
        });
    }
    // =========================================================
    // Lookup Tables
    // =========================================================

    private static void ConfigureLookups(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(c => c.CityId);

            entity.Property(c => c.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(c => c.Name)
                .IsUnique();
        });

        modelBuilder.Entity<University>(entity =>
        {
            entity.HasKey(u => u.UniversityId);

            entity.Property(u => u.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(u => u.Name)
                .IsUnique();

            // Used by HousingListing and SharedHousingListing
            // to ensure the university belongs to the selected city.
            entity.HasAlternateKey(u => new { u.UniversityId, u.CityId });

            entity.HasOne(u => u.City)
                .WithMany(c => c.Universities)
                .HasForeignKey(u => u.CityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HousingType>(entity =>
        {
            entity.HasKey(ht => ht.HousingTypeId);

            entity.Property(ht => ht.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(ht => ht.Name)
                .IsUnique();
        });

        modelBuilder.Entity<ServiceCategory>(entity =>
        {
            entity.HasKey(sc => sc.ServiceCategoryId);

            entity.Property(sc => sc.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(sc => sc.Name)
                .IsUnique();
        });

        modelBuilder.Entity<Amenity>(entity =>
        {
            entity.HasKey(a => a.AmenityId);

            entity.Property(a => a.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.Category)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(a => new { a.Name, a.Category })
                .IsUnique();
        });
    }

    // =========================================================
    // Housing Listings
    // =========================================================

    private static void ConfigureHousing(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HousingListing>(entity =>
        {
            entity.HasKey(h => h.HousingId);

            entity.Property(h => h.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(h => h.Description)
                .HasMaxLength(3000);

            entity.Property(h => h.Notes)
                .HasMaxLength(2000);

            entity.Property(h => h.GeneralAddress)
                .HasMaxLength(300)
                .IsRequired(false);

            entity.Property(h => h.DetailedAddress)
                .HasMaxLength(500);

            entity.Property(h => h.MonthlyPrice)
                .HasColumnType("decimal(10,2)");
            entity.Property(h => h.ContactPhone)
                .HasMaxLength(30)
                .IsRequired(false);

            entity.Property(h => h.GenderType)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(h => h.Status)
                .HasConversion<int>()
                .HasDefaultValue(ListingStatus.Active);

            entity.Property(h => h.IsFurnished)
                .HasDefaultValue(false);

            entity.Property(h => h.IsHiddenByAdmin)
                .HasDefaultValue(false);

            entity.Property(h => h.IsFeatured)
                .HasDefaultValue(false);

            entity.Property(h => h.IsVerified)
                .HasDefaultValue(false);
            entity.Property(h => h.MaxMonthlyPrice)
              .HasColumnType("decimal(10,2)");
            entity.Property(h => h.CreatedAt)
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_HousingListing_MonthlyPrice",
                    "[MonthlyPrice] >= 0");

                t.HasCheckConstraint(
        "CK_HousingListing_WalkingMinutes",
        "[WalkingMinutesToUniversity] IS NULL OR [WalkingMinutesToUniversity] >= 0");
            });

            entity.HasIndex(h => h.OwnerId);
            entity.HasIndex(h => h.CityId);
            entity.HasIndex(h => h.UniversityId);
            entity.HasIndex(h => h.HousingTypeId);
            entity.HasIndex(h => h.Status);
            entity.HasIndex(h => new { h.IsFeatured, h.Status, h.IsHiddenByAdmin });

            entity.HasOne(h => h.Owner)
                .WithMany(u => u.HousingListings)
                .HasForeignKey(h => h.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.City)
                .WithMany(c => c.HousingListings)
                .HasForeignKey(h => h.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.University)
                .WithMany(u => u.HousingListings)
                .HasForeignKey(h => new { h.UniversityId, h.CityId })
                .HasPrincipalKey(u => new { u.UniversityId, u.CityId })
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.HousingType)
                .WithMany(ht => ht.HousingListings)
                .HasForeignKey(h => h.HousingTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Housing Details: one-to-one
        modelBuilder.Entity<HousingDetails>(entity =>
        {
            entity.HasKey(hd => hd.HousingId);

            entity.Property(hd => hd.AreaSqm)
                .HasColumnType("decimal(8,2)");

            entity.HasOne(hd => hd.HousingListing)
                .WithOne(h => h.Details)
                .HasForeignKey<HousingDetails>(hd => hd.HousingId)
                .OnDelete(DeleteBehavior.Cascade);
        
        entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_HousingDetails_BuildingFloorsCount",
                    "[BuildingFloorsCount] >= 0");

                t.HasCheckConstraint(
                    "CK_HousingDetails_UnitFloorNumber",
                    "[UnitFloorNumber] >= 0");

                t.HasCheckConstraint(
                    "CK_HousingDetails_BuildingApartmentsCount",
                    "[BuildingApartmentsCount] >= 0");

                t.HasCheckConstraint(
                    "CK_HousingDetails_AreaSqm",
                    "[AreaSqm] IS NULL OR [AreaSqm] > 0");

                t.HasCheckConstraint(
                    "CK_HousingDetails_Counts",
                    "[BathroomsCount] >= 0 AND [LivingRoomsCount] >= 0");
            });
        });

        // Housing Rooms: one-to-many
        modelBuilder.Entity<HousingRoom>(entity =>
        {
            entity.HasKey(r => r.RoomId);

            entity.Property(r => r.RoomName)
                .HasMaxLength(100);

            entity.Property(r => r.Capacity)
                .IsRequired(false);

            entity.Property(r => r.OccupiedCount)
                .HasDefaultValue(0);

            entity.Property(r => r.IsReservedAsWhole)
                .HasDefaultValue(false);
            entity.Property(r => r.MonthlyPrice)
                .HasColumnType("decimal(10,2)");
            entity.HasIndex(r => r.HousingId);

            entity.HasOne(r => r.HousingListing)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HousingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_HousingRoom_Capacity",
                    "[Capacity] > 0");

                t.HasCheckConstraint(
                    "CK_HousingRoom_OccupiedCount",
                    "[OccupiedCount] >= 0 AND [OccupiedCount] <= [Capacity]");

                t.HasCheckConstraint(
                    "CK_HousingRoom_ItemCounts",
                    "[BedsCount] >= 0 AND [WardrobesCount] >= 0 AND " +
                    "[DesksCount] >= 0 AND [DeskChairsCount] >= 0 AND " +
                    "[ClothesRacksCount] >= 0");
            });
        });

        // Housing Amenities: many-to-many
        modelBuilder.Entity<HousingAmenity>(entity =>
        {
            entity.HasKey(ha => new { ha.HousingId, ha.AmenityId });

            entity.HasOne(ha => ha.HousingListing)
                .WithMany(h => h.HousingAmenities)
                .HasForeignKey(ha => ha.HousingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ha => ha.Amenity)
                .WithMany(a => a.HousingAmenities)
                .HasForeignKey(ha => ha.AmenityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Housing Images: one-to-many
        modelBuilder.Entity<HousingImage>(entity =>
        {
            entity.HasKey(i => i.ImageId);

            entity.Property(i => i.ImageUrl)
                .HasMaxLength(1000)
                .IsRequired(false);

            entity.Property(i => i.PublicId)
                .HasMaxLength(300)
                .IsRequired(false);

            entity.Property(i => i.IsCover)
                .HasDefaultValue(false);

            entity.Property(i => i.DisplayOrder)
                .HasDefaultValue(0);

            entity.HasIndex(i => new { i.HousingId, i.DisplayOrder });

            // Only one cover image per housing listing.
            entity.HasIndex(i => i.HousingId)
                .IsUnique()
                .HasFilter("[IsCover] = 1");

            entity.HasOne(i => i.HousingListing)
                .WithMany(h => h.Images)
                .HasForeignKey(i => i.HousingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    // =========================================================
    // Shared Housing
    // =========================================================

    private static void ConfigureSharedHousing(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SharedHousingListing>(entity =>
        {
            entity.HasKey(sh => sh.SharedHousingId);

            entity.Property(sh => sh.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(sh => sh.GeneralAddress)
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(sh => sh.DetailedAddress)
                .HasMaxLength(500);

            entity.Property(sh => sh.MonthlyPrice)
                .HasColumnType("decimal(10,2)");

            entity.Property(sh => sh.GenderType)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(sh => sh.RoommateDescription)
                .HasMaxLength(2000);

            entity.Property(sh => sh.OtherHabits)
                .HasMaxLength(2000);

            entity.Property(sh => sh.Major)
                .HasMaxLength(150);

            entity.Property(sh => sh.StudyYear)
                .HasMaxLength(50);

            entity.Property(sh => sh.ContactPhone)
                .HasMaxLength(30)
                .IsRequired(false);

            entity.Property(sh => sh.Status)
                .HasConversion<int>()
                .HasDefaultValue(ListingStatus.Active);

            entity.Property(sh => sh.IsHiddenByAdmin)
                .HasDefaultValue(false);

            entity.Property(sh => sh.IsFeatured)
                .HasDefaultValue(false);

            entity.Property(sh => sh.CreatedAt)
                .IsRequired();

            entity.Property(sh => sh.RoommatesNeeded)
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_SharedHousing_MonthlyPrice",
                    "[MonthlyPrice] >= 0");

                t.HasCheckConstraint(
                    "CK_SharedHousing_RoommatesNeeded",
                    "[RoommatesNeeded] > 0");
            });

            entity.HasIndex(sh => sh.StudentId);
            entity.HasIndex(sh => sh.CityId);
            entity.HasIndex(sh => sh.UniversityId);
            entity.HasIndex(sh => sh.Status);
            entity.HasIndex(sh => new { sh.IsFeatured, sh.Status, sh.IsHiddenByAdmin });

            entity.HasOne(sh => sh.Student)
                .WithMany(u => u.SharedHousingListings)
                .HasForeignKey(sh => sh.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sh => sh.City)
                .WithMany(c => c.SharedHousingListings)
                .HasForeignKey(sh => sh.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sh => sh.University)
                .WithMany(u => u.SharedHousingListings)
                .HasForeignKey(sh => new { sh.UniversityId, sh.CityId })
                .HasPrincipalKey(u => new { u.UniversityId, u.CityId })
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // =========================================================
    // Services
    // =========================================================

    private static void ConfigureServices(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(s => s.ServiceId);

            entity.Property(s => s.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(s => s.Description)
                .HasMaxLength(2000);

            entity.Property(s => s.ContactPhone)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(s => s.SocialMediaAccount)
                .HasMaxLength(300);

            entity.Property(s => s.WorkingHours)
                .HasMaxLength(300);

            entity.Property(s => s.Address)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(s => s.ImageUrl)
                .HasMaxLength(1000);

            entity.Property(s => s.ImagePublicId)
                .HasMaxLength(300);

            entity.Property(s => s.Status)
                .HasConversion<int>()
                .HasDefaultValue(ListingStatus.Active);

            entity.Property(s => s.IsHiddenByAdmin)
                .HasDefaultValue(false);

            entity.Property(s => s.IsFeatured)
                .HasDefaultValue(false);

            entity.Property(s => s.CreatedAt)
                .IsRequired();

            entity.HasIndex(s => s.ProviderId);
            entity.HasIndex(s => s.CityId);
            entity.HasIndex(s => s.ServiceCategoryId);
            entity.HasIndex(s => s.Status);
            entity.HasIndex(s => new { s.IsFeatured, s.Status, s.IsHiddenByAdmin });

            entity.HasOne(s => s.Provider)
                .WithMany(u => u.Services)
                .HasForeignKey(s => s.ProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.City)
                .WithMany(c => c.Services)
                .HasForeignKey(s => s.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.ServiceCategory)
                .WithMany(sc => sc.Services)
                .HasForeignKey(s => s.ServiceCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(s => s.Tags)
    .HasMaxLength(500);

            entity.Property(s => s.IsVerified)
                .HasDefaultValue(false);
            //entity.ToTable(t =>
            //{
            //    t.HasCheckConstraint(
            //        "CK_Service_WalkingMinutes",
            //        "[WalkingMinutesToUniversity] IS NULL OR [WalkingMinutesToUniversity] >= 0");
            //});
        });

        modelBuilder.Entity<HousingSearchLog>(e =>
        {
            e.HasIndex(x => x.ConversationId).IsUnique();
            e.Property(x => x.MaxPrice).HasColumnType("decimal(10,2)");
            e.Property(x => x.AmenityIds).HasMaxLength(500);
            e.HasMany(x => x.Results).WithOne().HasForeignKey(r => r.LogId);
        });

        modelBuilder.Entity<HousingSearchLogResult>(e =>
        {
            e.Property(x => x.PricePerPerson).HasColumnType("decimal(10,2)");
            e.HasOne(x => x.Housing).WithMany()
                .HasForeignKey(x => x.HousingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
