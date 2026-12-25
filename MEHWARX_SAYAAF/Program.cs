
using MEHWARX_SAYAAF.Data;
using MEHWARX_SAYAAF.Interfaces.Repositories;
using MEHWARX_SAYAAF.Interfaces.Services;
using MEHWARX_SAYAAF.Models;
using MEHWARX_SAYAAF.Models.Enums;
using MEHWARX_SAYAAF.Repositories;
using MEHWARX_SAYAAF.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// Controllers
builder.Services.AddControllers();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        config.GetConnectionString("DefaultConnection")
    )
);

// Identity
builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Disable Cookie Redirects for API
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

// Dependency Injection

// Repositories
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IUserService, UserService>();

// JWT Authentication
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultForbidScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = config["Jwt:Issuer"],
            ValidAudience = config["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!)
            ),

            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,

            ClockSkew = TimeSpan.Zero,

            NameClaimType = "sub",
            RoleClaimType = "role"
        };

        // Check Token Version
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var repo = context.HttpContext.RequestServices
                    .GetRequiredService<IAuthRepository>();

                if (
                    !int.TryParse(
                        context.Principal?.FindFirst("sub")?.Value,
                        out var userId
                    ) ||
                    !int.TryParse(
                        context.Principal?.FindFirst("token_version")?.Value,
                        out var version
                    ) ||
                    !await repo.IsTokenVersionValidAsync(userId, version)
                )
                {
                    context.Fail("Token revoked");
                }
            }
        };
    });

// Authorization
builder.Services.AddAuthorization();

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MEHWARX SAYAAF API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});
          builder.Services.AddScoped<IAdminHousingListingRepository, AdminHousingListingRepository>();
          builder.Services.AddScoped<IAdminHousingListingService, AdminHousingListingService>();
var app = builder.Build();
// مؤقت: احذفه بعد الاختبار
using (var scope = app.Services.CreateScope())
{
    var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

    if (!await roles.RoleExistsAsync("Admin"))
        await roles.CreateAsync(new ApplicationRole { Name = "Admin" });

    var user = await users.FindByIdAsync("1"); // حساب Admin Test
    if (user != null)
    {
        await users.RemoveFromRolesAsync(user, await users.GetRolesAsync(user));
        await users.AddToRoleAsync(user, "Admin");
    }
}
// مؤقت: إعلانات للاختبار
using (var testScope = app.Services.CreateScope())
{
    var testDb = testScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!testDb.Set<HousingListing>().Any(x => x.Title!.StartsWith("TEST-")))
    {
        var city = testDb.Set<City>().FirstOrDefault() ?? new City { Name = "Test City" };
        var type = testDb.Set<HousingType>().FirstOrDefault() ?? new HousingType { Name = "Test Type" };
        var university = testDb.Set<University>().First();

        HousingListing Make(string title, ListingStatus status, bool hidden) => new()
        {
            OwnerId = 1,
            Title = title,
            Description = "test",
            GeneralAddress = "test",
            DetailedAddress = "test",
            City = city,
            HousingType = type,
            University = university,
            MonthlyPrice = 100,
            Status = status,
            IsHiddenByAdmin = hidden
        };

        testDb.AddRange(
            Make("TEST-A", ListingStatus.Active, false),
            Make("TEST-B", ListingStatus.Draft, false),
            Make("TEST-C", ListingStatus.Deactivated, false),
            Make("TEST-D", ListingStatus.Active, true));
        testDb.SaveChanges();
    }

    foreach (var x in testDb.Set<HousingListing>().Where(x => x.Title!.StartsWith("TEST-")))
        Console.WriteLine($">>> {x.Title} = id {x.HousingId}");
}
// Seed Roles
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<ApplicationRole>>();

    Console.WriteLine("Starting Role Seeding...");

    await RoleSeeder.SeedRolesAsync(roleManager);

    Console.WriteLine("Roles Seeded Successfully!");
}
// Temporary test data
using (var seedScope = app.Services.CreateScope())
{
    var db = seedScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!db.Set<MEHWARX_SAYAAF.Models.University>().Any())
        db.Add(new MEHWARX_SAYAAF.Models.University
        {
            Name = "An-Najah",
            City = new MEHWARX_SAYAAF.Models.City { Name = "Nablus" }
        });

    if (!db.Set<MEHWARX_SAYAAF.Models.HousingType>().Any())
        db.Add(new MEHWARX_SAYAAF.Models.HousingType { Name = "Apartment" });

    db.SaveChanges();
}

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
