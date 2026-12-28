
using MEHWARX_SAYAAF.Models;
using MEHWARX_SAYAAF.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MEHWARX_SAYAAF.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        IWebHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
            return;

        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<ApplicationRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync();

        // 1. Roles
        await RoleSeeder.SeedRolesAsync(roleManager);

        // 2. Lookup data
        await SeedCitiesAsync(context);
        await SeedUniversitiesAsync(context);
        await SeedHousingTypesAsync(context);
        await SeedAmenitiesAsync(context);

        // Added: Service categories
        await SeedServiceCategoriesAsync(context);

        // 3. Test accounts
        var admin = await SeedAdminAsync(userManager);
        var owner = await SeedOwnerAsync(userManager);
        var provider = await SeedProviderAsync(userManager, context);
        var student = await SeedStudentAsync(userManager);

        // 4. Housing listings (existing)
        if (owner != null)
            await SeedHousingListingsAsync(context, owner);

        // Added: Services
        if (provider != null)
            await SeedServicesAsync(context, provider);

        // Added: Shared housing
        if (student != null)
            await SeedSharedHousingListingsAsync(context, student);
    }

    // --------------------------------------------------
    // Cities
    // --------------------------------------------------

    private static async Task SeedCitiesAsync(
        ApplicationDbContext context)
    {
        string[] cities =
        {
            "نابلس",
            "طولكرم",
            "جنين",
            "رام الله",
            "بيت لحم",
            "الخليل",
            "القدس",
            "قلقيلية",
            "طوباس",
            "سلفيت",
            "أريحا"
        };

        foreach (var name in cities)
        {
            bool exists = await context.Set<City>()
                .AnyAsync(c => c.Name == name);

            if (!exists)
            {
                context.Set<City>().Add(new City
                {
                    Name = name
                });
            }
        }

        await context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // Universities
    // --------------------------------------------------

    private static async Task SeedUniversitiesAsync(
        ApplicationDbContext context)
    {
        var universityData = new[]
        {
            new { Name = "جامعة النجاح الوطنية", City = "نابلس" },
            new { Name = "جامعة فلسطين التقنية - خضوري", City = "طولكرم" },
            new { Name = "الجامعة العربية الأمريكية", City = "جنين" },
            new { Name = "جامعة بيرزيت", City = "رام الله" },
            new { Name = "جامعة القدس", City = "القدس" },
            new { Name = "جامعة بيت لحم", City = "بيت لحم" },
            new { Name = "جامعة الخليل", City = "الخليل" }
        };

        foreach (var item in universityData)
        {
            bool exists = await context.Set<University>()
                .AnyAsync(u => u.Name == item.Name);

            if (exists)
                continue;

            var city = await context.Set<City>()
                .FirstAsync(c => c.Name == item.City);

            context.Set<University>().Add(new University
            {
                Name = item.Name,
                CityId = city.CityId
            });
        }

        await context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // Housing Types
    // --------------------------------------------------

    private static async Task SeedHousingTypesAsync(
        ApplicationDbContext context)
    {
        string[] types =
        {
            "استوديو",
            "غرفة",
            "شقة مشتركة"
        };

        foreach (var name in types)
        {
            bool exists = await context.Set<HousingType>()
                .AnyAsync(t => t.Name == name);

            if (!exists)
            {
                context.Set<HousingType>().Add(new HousingType
                {
                    Name = name
                });
            }
        }

        await context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // Amenities
    // --------------------------------------------------

    private static async Task SeedAmenitiesAsync(
        ApplicationDbContext context)
    {
        var amenities = new[]
        {
            // General
            new { Name = "ماء", Category = AmenityCategory.General },
            new { Name = "كهرباء", Category = AmenityCategory.General },
            new { Name = "إنترنت", Category = AmenityCategory.General },
            new { Name = "تدفئة", Category = AmenityCategory.General },
            new { Name = "تكييف", Category = AmenityCategory.General },
            new { Name = "مصعد", Category = AmenityCategory.General },
            new { Name = "موقف سيارات", Category = AmenityCategory.General },
            new { Name = "غسالة", Category = AmenityCategory.General },
            new { Name = "شرفة", Category = AmenityCategory.General },

            // Kitchen
            new { Name = "ثلاجة", Category = AmenityCategory.Kitchen },
            new { Name = "فرن", Category = AmenityCategory.Kitchen },
            new { Name = "غاز", Category = AmenityCategory.Kitchen },
            new { Name = "ميكروويف", Category = AmenityCategory.Kitchen },
            new { Name = "غسالة صحون", Category = AmenityCategory.Kitchen },
            new { Name = "أدوات مطبخ", Category = AmenityCategory.Kitchen },
            new { Name = "خزائن مطبخ", Category = AmenityCategory.Kitchen }
        };

        foreach (var item in amenities)
        {
            bool exists = await context.Set<Amenity>()
                .AnyAsync(a =>
                    a.Name == item.Name &&
                    a.Category == item.Category);

            if (!exists)
            {
                context.Set<Amenity>().Add(new Amenity
                {
                    Name = item.Name,
                    Category = item.Category
                });
            }
        }

        await context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // Service Categories (Added)
    // --------------------------------------------------

    private static async Task SeedServiceCategoriesAsync(
        ApplicationDbContext context)
    {
        string[] categories =
        {
            "مطاعم",
            "كافيهات",
            "بقالة وسوبرماركت",
            "مكتبات",
            "طباعة وتصوير",
            "صيدليات",
            "مغاسل",
            "صيانة",
            "خدمات إنترنت",
            "خدمات مياه وكهرباء"
        };

        foreach (var name in categories)
        {
            bool exists = await context.Set<ServiceCategory>()
                .AnyAsync(c => c.Name == name);

            if (!exists)
            {
                context.Set<ServiceCategory>().Add(
                    new ServiceCategory
                    {
                        Name = name
                    });
            }
        }

        await context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // Admin account
    // --------------------------------------------------

    private static async Task<ApplicationUser> SeedAdminAsync(
        UserManager<ApplicationUser> userManager)
    {
        const string email = "admin@mehwarx.test";
        const string password = "Admin@12345";

        var admin = await userManager.FindByEmailAsync(email);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "MEHWAR.X Admin",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                throw new Exception(
                    "Failed to create admin: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(admin, "Admin");

            if (!result.Succeeded)
                throw new Exception("Failed to assign Admin role.");
        }

        return admin;
    }

    // --------------------------------------------------
    // Housing Owner account
    // --------------------------------------------------

    private static async Task<ApplicationUser?> SeedOwnerAsync(
        UserManager<ApplicationUser> userManager)
    {
        const string email = "owner@mehwarx.test";
        const string password = "Owner@12345";

        var owner = await userManager.FindByEmailAsync(email);

        if (owner == null)
        {
            owner = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "Test Housing Owner",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(owner, password);

            if (!result.Succeeded)
            {
                throw new Exception(
                    "Failed to create test owner: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(owner, "HousingOwner"))
        {
            var result = await userManager.AddToRoleAsync(owner, "HousingOwner");

            if (!result.Succeeded)
                throw new Exception("Failed to assign HousingOwner role.");
        }

        return owner;
    }

    // --------------------------------------------------
    // Provider account (Added)
    // --------------------------------------------------

    private static async Task<ApplicationUser?> SeedProviderAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context)
    {
        const string email = "provider@mehwarx.test";
        const string password = "Provider@12345";

        var provider = await userManager.FindByEmailAsync(email);

        if (provider == null)
        {
            provider = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "Test Service Provider",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(provider, password);

            if (!result.Succeeded)
            {
                throw new Exception(
                    "Failed to create provider: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(provider, "Provider"))
        {
            var result = await userManager.AddToRoleAsync(provider, "Provider");

            if (!result.Succeeded)
                throw new Exception("Failed to assign Provider role.");
        }

        var profileExists = await context.Set<ProviderProfile>()
            .AnyAsync(p => p.UserId == provider.Id);

        if (!profileExists)
        {
            var city = await context.Set<City>()
                .FirstAsync(c => c.Name == "نابلس");

            var category = await context.Set<ServiceCategory>()
                .FirstAsync(c => c.Name == "صيانة");

            context.Set<ProviderProfile>().Add(new ProviderProfile
            {
                UserId = provider.Id,
                CityId = city.CityId,
                ServiceCategoryId = category.ServiceCategoryId
            });

            await context.SaveChangesAsync();
        }

        return provider;
    }

    // --------------------------------------------------
    // Student account (Added)
    // --------------------------------------------------

    private static async Task<ApplicationUser?> SeedStudentAsync(
        UserManager<ApplicationUser> userManager)
    {
        const string email = "student@mehwarx.test";
        const string password = "Student@12345";

        var student = await userManager.FindByEmailAsync(email);

        if (student == null)
        {
            student = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "Test Student",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(student, password);

            if (!result.Succeeded)
            {
                throw new Exception(
                    "Failed to create student: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(student, "Student"))
        {
            var result = await userManager.AddToRoleAsync(student, "Student");

            if (!result.Succeeded)
                throw new Exception("Failed to assign Student role.");
        }

        return student;
    }

    // --------------------------------------------------
    // Existing Housing Listings
    // --------------------------------------------------

    private static async Task SeedHousingListingsAsync(
        ApplicationDbContext context,
        ApplicationUser owner)
    {
        bool alreadySeeded = await context.Set<HousingListing>()
            .AnyAsync(h =>
                h.OwnerId == owner.Id &&
                h.Title.StartsWith("[SEED]"));

        if (alreadySeeded)
            return;

        var city = await context.Set<City>()
            .FirstAsync(c => c.Name == "نابلس");

        var university = await context.Set<University>()
            .FirstAsync(u => u.Name == "جامعة النجاح الوطنية");

        var studio = await context.Set<HousingType>()
            .FirstAsync(t => t.Name == "استوديو");

        var roomType = await context.Set<HousingType>()
            .FirstAsync(t => t.Name == "غرفة");

        var ownerProfileExists = await context.Set<HousingOwnerProfile>()
            .AnyAsync(p => p.UserId == owner.Id);

        if (!ownerProfileExists)
        {
            context.Set<HousingOwnerProfile>().Add(
                new HousingOwnerProfile
                {
                    UserId = owner.Id,
                    CityId = city.CityId
                });
        }

        var water = await context.Set<Amenity>()
            .FirstAsync(a => a.Name == "ماء");

        var internet = await context.Set<Amenity>()
            .FirstAsync(a => a.Name == "إنترنت");

        var refrigerator = await context.Set<Amenity>()
            .FirstAsync(a => a.Name == "ثلاجة");

        var balcony = await context.Set<Amenity>()
            .FirstAsync(a => a.Name == "شرفة");

        var firstListing = new HousingListing
        {
            OwnerId = owner.Id,
            Title = "[SEED] استوديو مفروش بالقرب من جامعة النجاح",
            Description = "استوديو مناسب للطلاب، مفروش ويحتوي على الخدمات الأساسية.",
            CityId = city.CityId,
            UniversityId = university.UniversityId,
            HousingTypeId = studio.HousingTypeId,
            GeneralAddress = "نابلس - رفيديا",
            DetailedAddress = "بالقرب من جامعة النجاح",
            MonthlyPrice = 850,
            GenderType = GenderType.Female,
            IsFurnished = true,
            ContactPhone = "0599000001",
            AvailableFrom = DateTime.UtcNow.Date,
            IncludesBills = false,
            IncludesInternet = true,
            IncludesWater = true,
            IncludesHeating = false,
            Status = ListingStatus.Active,
            WalkingMinutesToUniversity = 8,
            CreatedAt = DateTime.UtcNow,
            IsVerified = true,

            Details = new HousingDetails
            {
                AreaSqm = 45,
                BathroomsCount = 1,
                LivingRoomsCount = 1,
                HasSecurity = true,
                HasElevator = true,
                HasParking = false
            },

            Rooms = new List<HousingRoom>
            {
                new HousingRoom
                {
                    RoomName = "الغرفة الرئيسية",
                    Capacity = 2,
                    OccupiedCount = 0,
                    IsReservedAsWhole = false,
                    BedsCount = 2,
                    WardrobesCount = 2,
                    DesksCount = 2,
                    DeskChairsCount = 2,
                    ClothesRacksCount = 1,
                    NightstandsCount = 2,
                    HasPrivateBathroom = true,
                    HasWindow = true,
                    HasBalcony = true,
                    HasAC = true,
                    HasHeating = false
                }
            },

            HousingAmenities = new List<HousingAmenity>
            {
                new HousingAmenity { AmenityId = water.AmenityId },
                new HousingAmenity { AmenityId = internet.AmenityId },
                new HousingAmenity { AmenityId = refrigerator.AmenityId },
                new HousingAmenity { AmenityId = balcony.AmenityId }
            },

            Images = new List<HousingImage>
            {
                new HousingImage
                {
                    ImageUrl = "https://placehold.co/900x600?text=Studio",
                    IsCover = true,
                    DisplayOrder = 0
                }
            }
        };

        var secondListing = new HousingListing
        {
            OwnerId = owner.Id,
            Title = "[SEED] غرفة طلابية اقتصادية في رفيديا",
            Description = "غرفة مريحة مناسبة لطالب أو طالبة، وقريبة من المواصلات والخدمات.",
            CityId = city.CityId,
            UniversityId = university.UniversityId,
            HousingTypeId = roomType.HousingTypeId,
            GeneralAddress = "نابلس - رفيديا",
            DetailedAddress = "شارع الجامعة",
            MonthlyPrice = 450,
            GenderType = GenderType.Male,
            IsFurnished = true,
            ContactPhone = "0599000001",
            AvailableFrom = DateTime.UtcNow.Date,
            IncludesBills = false,
            IncludesInternet = false,
            IncludesWater = true,
            IncludesHeating = false,
            Status = ListingStatus.Active,
            WalkingMinutesToUniversity = 12,
            CreatedAt = DateTime.UtcNow,
            IsVerified = false,

            Details = new HousingDetails
            {
                AreaSqm = 25,
                BathroomsCount = 1,
                LivingRoomsCount = 0,
                HasSecurity = false,
                HasElevator = false,
                HasParking = false
            },

            Rooms = new List<HousingRoom>
            {
                new HousingRoom
                {
                    RoomName = "غرفة الطلاب",
                    Capacity = 1,
                    OccupiedCount = 0,
                    IsReservedAsWhole = true,
                    BedsCount = 1,
                    WardrobesCount = 1,
                    DesksCount = 1,
                    DeskChairsCount = 1,
                    ClothesRacksCount = 1,
                    NightstandsCount = 1,
                    HasPrivateBathroom = false,
                    HasWindow = true,
                    HasBalcony = false,
                    HasAC = false,
                    HasHeating = false
                }
            },

            HousingAmenities = new List<HousingAmenity>
            {
                new HousingAmenity { AmenityId = water.AmenityId }
            },

            Images = new List<HousingImage>
            {
                new HousingImage
                {
                    ImageUrl = "https://placehold.co/900x600?text=Student+Room",
                    IsCover = true,
                    DisplayOrder = 0
                }
            }
        };

        context.Set<HousingListing>().AddRange(
            firstListing,
            secondListing);

        await context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // Services (Added)
    // --------------------------------------------------

    private static async Task SeedServicesAsync(
        ApplicationDbContext context,
        ApplicationUser provider)
    {
        bool alreadySeeded = await context.Set<Service>()
            .AnyAsync(s =>
                s.ProviderId == provider.Id &&
                s.Name.StartsWith("[SEED]"));

        if (alreadySeeded)
            return;

        var city = await context.Set<City>()
            .FirstAsync(c => c.Name == "نابلس");

        var restaurantCategory = await context.Set<ServiceCategory>()
            .FirstAsync(c => c.Name == "مطاعم");

        var laundryCategory = await context.Set<ServiceCategory>()
            .FirstAsync(c => c.Name == "مغاسل");

        var printingCategory = await context.Set<ServiceCategory>()
            .FirstAsync(c => c.Name == "طباعة وتصوير");

        var services = new List<Service>
        {
            new Service
            {
                ProviderId = provider.Id,
                CityId = city.CityId,
                ServiceCategoryId = restaurantCategory.ServiceCategoryId,
                Name = "[SEED] مطعم الوجبة السريعة",
                Description = "مطعم يقدم وجبات متنوعة بأسعار مناسبة للطلاب.",
                ContactPhone = "0599111001",
                SocialMediaAccount = "https://instagram.com/example",
                WorkingHours = "يومياً من 10 صباحاً حتى 11 مساءً",
                Address = "نابلس - رفيديا",
                Status = ListingStatus.Active,
                IsHiddenByAdmin = false,
                IsFeatured = true,
                CreatedAt = DateTime.UtcNow
            },

            new Service
            {
                ProviderId = provider.Id,
                CityId = city.CityId,
                ServiceCategoryId = laundryCategory.ServiceCategoryId,
                Name = "[SEED] مغسلة الملابس الحديثة",
                Description = "خدمات غسيل وكي الملابس للطلاب.",
                ContactPhone = "0599111002",
                SocialMediaAccount = null,
                WorkingHours = "من السبت إلى الخميس",
                Address = "نابلس - شارع الجامعة",
                Status = ListingStatus.Active,
                IsHiddenByAdmin = false,
                IsFeatured = false,
                CreatedAt = DateTime.UtcNow
            },

            new Service
            {
                ProviderId = provider.Id,
                CityId = city.CityId,
                ServiceCategoryId = printingCategory.ServiceCategoryId,
                Name = "[SEED] مركز الطباعة والتصوير",
                Description = "طباعة مشاريع الجامعة وتصوير الأوراق والملفات.",
                ContactPhone = "0599111003",
                SocialMediaAccount = null,
                WorkingHours = "من 8 صباحاً حتى 6 مساءً",
                Address = "نابلس - بالقرب من جامعة النجاح",
                Status = ListingStatus.Active,
                IsHiddenByAdmin = false,
                IsFeatured = false,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Set<Service>().AddRange(services);

        await context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // Shared Housing Listings (Added)
    // --------------------------------------------------

    private static async Task SeedSharedHousingListingsAsync(
        ApplicationDbContext context,
        ApplicationUser student)
    {
        bool alreadySeeded = await context.Set<SharedHousingListing>()
            .AnyAsync(s =>
                s.StudentId == student.Id &&
                s.Title.StartsWith("[SEED]"));

        if (alreadySeeded)
            return;

        var city = await context.Set<City>()
            .FirstAsync(c => c.Name == "نابلس");

        var university = await context.Set<University>()
            .FirstAsync(u => u.Name == "جامعة النجاح الوطنية");

        var listings = new List<SharedHousingListing>
        {
            new SharedHousingListing
            {
                StudentId = student.Id,
                CityId = city.CityId,
                UniversityId = university.UniversityId,
                Title = "[SEED] طالبة تبحث عن شريكة سكن في رفيديا",
                GeneralAddress = "نابلس - رفيديا",
                DetailedAddress = "بالقرب من جامعة النجاح",
                ContactPhone = "0599222001",
                GenderType = GenderType.Female,
                Status = ListingStatus.Active,
                MonthlyPrice = 500,
                RoommatesNeeded = 1,
                RoommateDescription =
                    "أبحث عن طالبة هادئة ومرتبة للمشاركة في السكن.",
                OtherHabits =
                    "يفضل الالتزام بالنظافة والهدوء.",
                Major = "هندسة حاسوب",
                StudyYear =3,
                IsHiddenByAdmin = false,
                IsFeatured = false,
                CreatedAt = DateTime.UtcNow
            },

            new SharedHousingListing
            {
                StudentId = student.Id,
                CityId = city.CityId,
                UniversityId = university.UniversityId,
                Title = "[SEED] طالب يبحث عن شريك سكن",
                GeneralAddress = "نابلس - شارع الجامعة",
                DetailedAddress = "منطقة قريبة من المواصلات",
                ContactPhone = "0599222002",
                GenderType = GenderType.Male,
                Status = ListingStatus.Active,
                MonthlyPrice = 400,
                RoommatesNeeded = 2,
                RoommateDescription =
                    "أبحث عن طلاب لمشاركة شقة قريبة من الجامعة.",
                OtherHabits =
                    "أفضل السكن الهادئ والمنظم.",
                Major = "تكنولوجيا المعلومات",
                StudyYear = 3,
                IsHiddenByAdmin = false,
                IsFeatured = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Set<SharedHousingListing>().AddRange(listings);

        await context.SaveChangesAsync();
    }
}
