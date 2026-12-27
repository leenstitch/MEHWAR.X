using System.Text;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Application.Services;
using MEHWAR.Core.Entities.Identity;
using MEHWAR.Infrastructure.Data;
using MEHWAR.Infrastructure.Data.Seed;
using MEHWAR.Infrastructure.Repositories;
using MEHWAR.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MEHWARX.Extensions;
using Microsoft.OpenApi;
using CloudinaryDotNet;
using MEHWAR.Infrastructure.Settings;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddUserSecrets<Program>();
var config = builder.Configuration;

var cloudinarySettings = config
    .GetSection("Cloudinary")
    .Get<CloudinarySettings>()
    ?? throw new InvalidOperationException("Cloudinary settings are missing.");

var cloudinaryAccount = new Account(
    cloudinarySettings.CloudName,
    cloudinarySettings.ApiKey,
    cloudinarySettings.ApiSecret);

var cloudinary = new Cloudinary(cloudinaryAccount);

builder.Services.AddSingleton(cloudinary);
var connectionString = config.GetConnectionString("DefaultConnection");

builder.Services.AddApiSecurity(config);
// Small bodies by default; the image upload endpoint raises its own limit.
builder.WebHost.ConfigureKestrel(o =>
{
    o.AddServerHeader = false;
    o.Limits.MaxRequestBodySize = 1024 * 1024;
});

Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
Console.WriteLine($"Content Root: {builder.Environment.ContentRootPath}");
Console.WriteLine($"Connection String Loaded: {!string.IsNullOrWhiteSpace(connectionString)}");

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseSqlServer(config.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentityCore<ApplicationUser>(o =>
{
    o.User.RequireUniqueEmail = false;
    o.Password.RequiredLength = 10;
    o.Password.RequireUppercase = false;
    o.Password.RequireNonAlphanumeric = false;
})
.AddRoles<ApplicationRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddApplicationServices();
// JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = config["Jwt:Issuer"],
            ValidAudience = config["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
            ValidateIssuerSigningKey = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "sub",
            RoleClaimType = "role"
        };
        o.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var repo = context.HttpContext.RequestServices.GetRequiredService<IAuthRepository>();
                if (!int.TryParse(context.Principal?.FindFirst("sub")?.Value, out var userId) ||
                    !int.TryParse(context.Principal?.FindFirst("token_version")?.Value, out var version) ||
                    !await repo.IsTokenVersionValidAsync(userId, version))
                    context.Fail("Token revoked");
            }
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

builder.Services.AddHttpClient();
var app = builder.Build();
//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;

//    await RoleSeeder.SeedRolesAsync(
//        services.GetRequiredService<RoleManager<ApplicationRole>>()
//    );
//}
//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;
//    await RoleSeeder.SeedRolesAsync(services.GetRequiredService<RoleManager<ApplicationRole>>());
//    await AdminSeeder.SeedAdminAsync(
//        services.GetRequiredService<UserManager<ApplicationUser>>(),
//        services.GetRequiredService<IConfiguration>());
//}

app.UseSecurityHeaders();
app.UseSafeErrors();
app.UseSwagger();
app.UseSwaggerUI();
//if (app.Environment.IsDevelopment() || config.GetValue<bool>("EnableSwagger"))
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//if (!app.Environment.IsDevelopment())
//{
//    app.UseHsts();
//}
app.UseHttpsRedirection();

app.UseCors(SecurityExtensions.CorsPolicy);

app.UseAuthentication();

// After authentication so limits can be per user
app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();
app.Run();
