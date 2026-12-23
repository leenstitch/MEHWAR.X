using System.Text;
using MEHWAR.Application.Exceptions;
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

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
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
    o.Password.RequiredLength = 8;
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

app.UseSwagger();
app.UseSwaggerUI();

app.Use(async (context, next) =>
{
    try { await next(); }
    catch (AuthException ex)
    {
        context.Response.StatusCode = ex.StatusCode;
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
});


app.UseHttpsRedirection();

app.UseCors("FrontendPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();
app.Run();
