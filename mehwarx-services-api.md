# MEHWAR.X – Services API (تطبيق يدوي)

## قبل ما تبدأ: افتراضات لازم تطابقها مع مشروعك

| الافتراض | إذا مشروعك مختلف |
|---|---|
| ASP.NET Core ‏8 + EF Core | TimeOnly مع multipart بدها ‎.NET 7 أو أحدث |
| الـ namespace هو `MehwarX` | بدّله |
| الـ DbContext اسمه `AppDbContext` | بدّله |
| `UserId` من نوع `int` ومخزن في Claim ‏`NameIdentifier` | إذا `string` أو `Guid` عدّل `ProviderId` في كل الملفات |
| `Service.ProviderId` هو نفسه Id المستخدم | إذا في جدول Provider منفصل، لازم تجيب Id الـ Provider من الـ UserId |
| موجود: `City` و`University` و`ServiceCategory` (كل واحد فيه `Name`) و`ListingStatus.Active` | عدّل الأسماء |
| الخدمة الجديدة حالتها `Active` | إذا لازم موافقة الأدمن أولًا، غيّرها في `CreateAsync` |
| `PUT` تعديل كامل: الفرونت يرسل كل الحقول، والاختياري الفارغ ينمسح، والصورة وحدها تبقى إذا ما انبعتت | |

ابدأ على الفرع الصح:

```bash
git switch backend
git pull
dotnet add package CloudinaryDotNet   # فقط إذا مش مضافة
```

---

## 1) `Enums/PriceLevel.cs`

```csharp
namespace MehwarX.Enums;

public enum PriceLevel
{
    Economic = 0,
    Medium = 1,
    High = 2
}
```

## 2) `Entities/Service.cs`

**لا تستبدل الملف.** أضف فقط الخصائص الناقصة:

```csharp
public int Id { get; set; }
public int ProviderId { get; set; }

public string Name { get; set; } = string.Empty;
public string Description { get; set; } = string.Empty;

public int ServiceCategoryId { get; set; }
public ServiceCategory ServiceCategory { get; set; } = null!;

public int CityId { get; set; }
public City City { get; set; } = null!;

public int? UniversityId { get; set; }
public University? University { get; set; }

public string Address { get; set; } = string.Empty;
public string ContactPhone { get; set; } = string.Empty;
public string? SocialMediaAccount { get; set; }
public TimeOnly? OpenTime { get; set; }
public TimeOnly? CloseTime { get; set; }

public string ImageUrl { get; set; } = string.Empty;
public string ImagePublicId { get; set; } = string.Empty;

public string? Tags { get; set; }
public int? WalkingMinutesToUniversity { get; set; }
public PriceLevel PriceLevel { get; set; }

public bool IsFeatured { get; set; }
public bool IsVerified { get; set; }
public bool IsHiddenByAdmin { get; set; }
public bool IsHiddenByProvider { get; set; }
public ListingStatus Status { get; set; }
public DateTime CreatedAt { get; set; }
```

## 3) `AppDbContext.OnModelCreating`

```csharp
modelBuilder.Entity<Service>(e =>
{
    e.Property(x => x.Name).HasMaxLength(150);
    e.Property(x => x.Description).HasMaxLength(2000);
    e.Property(x => x.Address).HasMaxLength(300);
    e.Property(x => x.ContactPhone).HasMaxLength(20);
    e.Property(x => x.SocialMediaAccount).HasMaxLength(100);
    e.Property(x => x.Tags).HasMaxLength(500);

    e.HasOne(x => x.ServiceCategory).WithMany()
        .HasForeignKey(x => x.ServiceCategoryId).OnDelete(DeleteBehavior.Restrict);
    e.HasOne(x => x.City).WithMany()
        .HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
    e.HasOne(x => x.University).WithMany()
        .HasForeignKey(x => x.UniversityId).OnDelete(DeleteBehavior.Restrict);
});
```

إذا العلاقة معرّفة أصلًا (مثلًا `ServiceCategory` فيها `ICollection<Service> Services`) استخدم `.WithMany(c => c.Services)` بدل `.WithMany()`.

---

## 4) `DTOs/Services/ServiceDtos.cs`

```csharp
using System.ComponentModel.DataAnnotations;
using MehwarX.Enums;

namespace MehwarX.DTOs.Services;

public abstract class ServiceFormDto
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required, Range(1, int.MaxValue)]
    public int? ServiceCategoryId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? CityId { get; set; }

    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [Required, Phone, StringLength(20, MinimumLength = 7)]
    public string ContactPhone { get; set; } = string.Empty;

    [StringLength(100)]
    public string? SocialMediaAccount { get; set; }

    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }

    [StringLength(500)]
    public string? Tags { get; set; }

    [Range(1, int.MaxValue)]
    public int? UniversityId { get; set; }

    [Range(0, 600)]
    public int? WalkingMinutesToUniversity { get; set; }

    [Required, EnumDataType(typeof(PriceLevel))]
    public PriceLevel? PriceLevel { get; set; }
}

public class CreateServiceDto : ServiceFormDto
{
    [Required]
    public IFormFile Image { get; set; } = null!;
}

public class UpdateServiceDto : ServiceFormDto
{
    public IFormFile? Image { get; set; }
}

public class ServiceQueryDto
{
    public int? CategoryId { get; set; }
    public int? CityId { get; set; }
    public int? UniversityId { get; set; }

    [Range(0, int.MaxValue)]
    public int? MaxWalkingMinutes { get; set; }

    public string? PriceLevel { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class ServiceResponseDto
{
    public int ServiceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ServiceCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? SocialMediaAccount { get; set; }
    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Tags { get; set; }
    public int? UniversityId { get; set; }
    public string? UniversityName { get; set; }
    public int? WalkingMinutesToUniversity { get; set; }
    public string PriceLevel { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MyServiceDto : ServiceResponseDto
{
    public bool IsHiddenByProvider { get; set; }
    public bool IsHiddenByAdmin { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class ServiceCardDto
{
    public int ServiceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string? UniversityName { get; set; }
    public int? WalkingMinutesToUniversity { get; set; }
    public string PriceLevel { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }
    public string ContactPhone { get; set; } = string.Empty;
    public string? SocialMediaAccount { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsVerified { get; set; }
}

// إذا عندك PagedResult جاهز استخدمه بدل هذا
public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
```

---

## 5) `Repositories/IServiceRepository.cs`

```csharp
using MehwarX.Entities;
using MehwarX.Enums;

namespace MehwarX.Repositories;

public record ServiceFilter(
    int? CategoryId, int? CityId, int? UniversityId,
    int? MaxWalkingMinutes, PriceLevel? PriceLevel, string? Search);

public interface IServiceRepository
{
    Task AddAsync(Service service);
    Task<Service?> GetByIdAsync(int id);
    Task<Service?> GetDetailsAsync(int id);
    Task<(List<Service> Items, int Total)> GetPublicAsync(ServiceFilter filter, int page, int pageSize);
    Task<(List<Service> Items, int Total)> GetByProviderAsync(int providerId, int page, int pageSize);
    Task<bool> CategoryExistsAsync(int id);
    Task<bool> CityExistsAsync(int id);
    Task<bool> UniversityExistsAsync(int id);
    Task SaveChangesAsync();
}
```

## 6) `Repositories/ServiceRepository.cs`

```csharp
using MehwarX.Data;
using MehwarX.Entities;
using MehwarX.Enums;
using Microsoft.EntityFrameworkCore;

namespace MehwarX.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly AppDbContext _db;
    public ServiceRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Service service) => await _db.Set<Service>().AddAsync(service);

    public Task<Service?> GetByIdAsync(int id) =>
        _db.Set<Service>().FirstOrDefaultAsync(s => s.Id == id);

    public Task<Service?> GetDetailsAsync(int id) =>
        WithDetails().FirstOrDefaultAsync(s => s.Id == id);

    public Task<(List<Service> Items, int Total)> GetPublicAsync(ServiceFilter f, int page, int pageSize)
    {
        var q = WithDetails().Where(s =>
            s.Status == ListingStatus.Active &&
            !s.IsHiddenByAdmin &&
            !s.IsHiddenByProvider);

        if (f.CategoryId.HasValue) q = q.Where(s => s.ServiceCategoryId == f.CategoryId);
        if (f.CityId.HasValue) q = q.Where(s => s.CityId == f.CityId);
        if (f.UniversityId.HasValue) q = q.Where(s => s.UniversityId == f.UniversityId);
        if (f.MaxWalkingMinutes.HasValue)
            q = q.Where(s => s.WalkingMinutesToUniversity <= f.MaxWalkingMinutes);
        if (f.PriceLevel.HasValue) q = q.Where(s => s.PriceLevel == f.PriceLevel);
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var term = f.Search.Trim();
            q = q.Where(s => s.Name.Contains(term) || s.Description.Contains(term));
        }

        var ordered = q.OrderByDescending(s => s.IsFeatured)
                       .ThenByDescending(s => s.CreatedAt)
                       .ThenByDescending(s => s.Id);

        return PageAsync(ordered, page, pageSize);
    }

    public Task<(List<Service> Items, int Total)> GetByProviderAsync(int providerId, int page, int pageSize)
    {
        var q = WithDetails()
            .Where(s => s.ProviderId == providerId)
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id);

        return PageAsync(q, page, pageSize);
    }

    public Task<bool> CategoryExistsAsync(int id) => _db.Set<ServiceCategory>().AnyAsync(x => x.Id == id);
    public Task<bool> CityExistsAsync(int id) => _db.Set<City>().AnyAsync(x => x.Id == id);
    public Task<bool> UniversityExistsAsync(int id) => _db.Set<University>().AnyAsync(x => x.Id == id);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();

    private IQueryable<Service> WithDetails() =>
        _db.Set<Service>().AsNoTracking()
            .Include(s => s.ServiceCategory)
            .Include(s => s.City)
            .Include(s => s.University);

    private static async Task<(List<Service>, int)> PageAsync(IQueryable<Service> q, int page, int pageSize)
    {
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }
}
```

---

## 7) رفع الصور

**إذا عندك خدمة رفع صور في المشروع، استخدمها** وبدّل `IImageService` فيها، وتخطَّ هذا القسم.

`Services/IImageService.cs`

```csharp
namespace MehwarX.Services;

public interface IImageService
{
    Task<(string Url, string PublicId)> UploadAsync(IFormFile file);
    Task DeleteAsync(string publicId);
}
```

`Services/CloudinaryImageService.cs`

```csharp
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace MehwarX.Services;

public class CloudinaryImageService : IImageService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryImageService(IConfiguration config)
    {
        _cloudinary = new Cloudinary(new Account(
            config["Cloudinary:CloudName"],
            config["Cloudinary:ApiKey"],
            config["Cloudinary:ApiSecret"]));
    }

    public async Task<(string Url, string PublicId)> UploadAsync(IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        var result = await _cloudinary.UploadAsync(new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = "mehwarx/services"
        });

        if (result.Error != null)
            throw new InvalidOperationException(result.Error.Message);

        return (result.SecureUrl.ToString(), result.PublicId);
    }

    public async Task DeleteAsync(string publicId) =>
        await _cloudinary.DestroyAsync(new DeletionParams(publicId));
}
```

---

## 8) `Services/ServiceException.cs`

```csharp
namespace MehwarX.Services;

public class ServiceException : Exception
{
    public int StatusCode { get; }
    public ServiceException(int statusCode, string message) : base(message) => StatusCode = statusCode;
}
```

## 9) `Services/IServiceService.cs`

```csharp
using MehwarX.DTOs.Services;

namespace MehwarX.Services;

public interface IServiceService
{
    Task<ServiceResponseDto> CreateAsync(CreateServiceDto dto, int providerId);
    Task<ServiceResponseDto> UpdateAsync(int id, UpdateServiceDto dto, int providerId);
    Task<PagedResult<ServiceCardDto>> GetAllAsync(ServiceQueryDto query);
    Task<PagedResult<MyServiceDto>> GetMineAsync(int providerId, int page, int pageSize);
    Task SetHiddenAsync(int id, int providerId, bool hidden);
}
```

## 10) `Services/ServiceService.cs`

```csharp
using MehwarX.DTOs.Services;
using MehwarX.Entities;
using MehwarX.Enums;
using MehwarX.Repositories;

namespace MehwarX.Services;

public class ServiceService : IServiceService
{
    private const long MaxImageBytes = 5 * 1024 * 1024;
    private static readonly string[] AllowedTypes = { "image/jpeg", "image/png", "image/webp" };

    private readonly IServiceRepository _repo;
    private readonly IImageService _images;
    private readonly ILogger<ServiceService> _logger;

    public ServiceService(IServiceRepository repo, IImageService images, ILogger<ServiceService> logger)
    {
        _repo = repo;
        _images = images;
        _logger = logger;
    }

    public async Task<ServiceResponseDto> CreateAsync(CreateServiceDto dto, int providerId)
    {
        await ValidateReferencesAsync(dto);
        ValidateImage(dto.Image);

        var (url, publicId) = await _images.UploadAsync(dto.Image);

        var service = new Service
        {
            ProviderId = providerId,
            ImageUrl = url,
            ImagePublicId = publicId,
            Status = ListingStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
        Apply(service, dto);

        try
        {
            await _repo.AddAsync(service);
            await _repo.SaveChangesAsync();
        }
        catch
        {
            await TryDeleteImageAsync(publicId);
            throw;
        }

        return Map<ServiceResponseDto>((await _repo.GetDetailsAsync(service.Id))!);
    }

    public async Task<ServiceResponseDto> UpdateAsync(int id, UpdateServiceDto dto, int providerId)
    {
        var service = await GetOwnedAsync(id, providerId);
        await ValidateReferencesAsync(dto);

        string? oldPublicId = null;
        string? newPublicId = null;

        if (dto.Image != null)
        {
            ValidateImage(dto.Image);
            var (url, publicId) = await _images.UploadAsync(dto.Image);
            oldPublicId = service.ImagePublicId;
            newPublicId = publicId;
            service.ImageUrl = url;
            service.ImagePublicId = publicId;
        }

        Apply(service, dto);

        try
        {
            await _repo.SaveChangesAsync();
        }
        catch
        {
            if (newPublicId != null) await TryDeleteImageAsync(newPublicId);
            throw;
        }

        // نحذف القديمة فقط بعد نجاح الحفظ
        if (!string.IsNullOrEmpty(oldPublicId)) await TryDeleteImageAsync(oldPublicId);

        return Map<ServiceResponseDto>((await _repo.GetDetailsAsync(id))!);
    }

    public async Task<PagedResult<ServiceCardDto>> GetAllAsync(ServiceQueryDto query)
    {
        PriceLevel? priceLevel = null;
        if (!string.IsNullOrWhiteSpace(query.PriceLevel))
        {
            if (!Enum.TryParse<PriceLevel>(query.PriceLevel, true, out var parsed) || !Enum.IsDefined(parsed))
                throw new ServiceException(400, "Invalid priceLevel.");
            priceLevel = parsed;
        }

        var (page, pageSize) = Normalize(query.Page, query.PageSize);
        var filter = new ServiceFilter(query.CategoryId, query.CityId, query.UniversityId,
            query.MaxWalkingMinutes, priceLevel, query.Search);

        var (items, total) = await _repo.GetPublicAsync(filter, page, pageSize);
        return new PagedResult<ServiceCardDto>(items.Select(ToCard).ToList(), page, pageSize, total);
    }

    public async Task<PagedResult<MyServiceDto>> GetMineAsync(int providerId, int page, int pageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);
        var (items, total) = await _repo.GetByProviderAsync(providerId, page, pageSize);

        var result = items.Select(s =>
        {
            var dto = Map<MyServiceDto>(s);
            dto.IsHiddenByProvider = s.IsHiddenByProvider;
            dto.IsHiddenByAdmin = s.IsHiddenByAdmin;
            dto.Status = s.Status.ToString();
            return dto;
        }).ToList();

        return new PagedResult<MyServiceDto>(result, page, pageSize, total);
    }

    public async Task SetHiddenAsync(int id, int providerId, bool hidden)
    {
        var service = await GetOwnedAsync(id, providerId);

        if (!hidden && service.IsHiddenByAdmin)
            throw new ServiceException(403, "This service is hidden by the admin.");

        service.IsHiddenByProvider = hidden;   // الـ Status ما بتغير
        await _repo.SaveChangesAsync();
    }

    private async Task<Service> GetOwnedAsync(int id, int providerId)
    {
        var service = await _repo.GetByIdAsync(id)
            ?? throw new ServiceException(404, "Service not found.");

        if (service.ProviderId != providerId)
            throw new ServiceException(403, "You do not own this service.");

        return service;
    }

    private async Task ValidateReferencesAsync(ServiceFormDto dto)
    {
        if (!await _repo.CategoryExistsAsync(dto.ServiceCategoryId!.Value))
            throw new ServiceException(400, "Invalid service category.");
        if (!await _repo.CityExistsAsync(dto.CityId!.Value))
            throw new ServiceException(400, "Invalid city.");
        if (dto.UniversityId.HasValue && !await _repo.UniversityExistsAsync(dto.UniversityId.Value))
            throw new ServiceException(400, "Invalid university.");
    }

    private static void ValidateImage(IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaxImageBytes)
            throw new ServiceException(400, "Image must be between 1 byte and 5 MB.");
        if (!AllowedTypes.Contains(file.ContentType.ToLowerInvariant()))
            throw new ServiceException(400, "Only JPG, PNG and WEBP images are allowed.");
    }

    private async Task TryDeleteImageAsync(string publicId)
    {
        try { await _images.DeleteAsync(publicId); }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to delete image {PublicId}", publicId); }
    }

    private static void Apply(Service s, ServiceFormDto dto)
    {
        s.Name = dto.Name.Trim();
        s.Description = dto.Description.Trim();
        s.ServiceCategoryId = dto.ServiceCategoryId!.Value;
        s.CityId = dto.CityId!.Value;
        s.Address = dto.Address.Trim();
        s.ContactPhone = dto.ContactPhone.Trim();
        s.SocialMediaAccount = dto.SocialMediaAccount?.Trim();
        s.OpenTime = dto.OpenTime;
        s.CloseTime = dto.CloseTime;
        s.Tags = dto.Tags == null ? null : string.Join(",", SplitTags(dto.Tags));
        s.UniversityId = dto.UniversityId;
        s.WalkingMinutesToUniversity = dto.UniversityId.HasValue ? dto.WalkingMinutesToUniversity : null;
        s.PriceLevel = dto.PriceLevel!.Value;
    }

    private static List<string> SplitTags(string? tags) =>
        (tags ?? "")
            .Split(new[] { ',', '،' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static (int, int) Normalize(int page, int pageSize) =>
        (Math.Clamp(page, 1, 100_000), Math.Clamp(pageSize, 1, 50));

    private static T Map<T>(Service s) where T : ServiceResponseDto, new() => new()
    {
        ServiceId = s.Id,
        Name = s.Name,
        Description = s.Description,
        ServiceCategoryId = s.ServiceCategoryId,
        CategoryName = s.ServiceCategory.Name,
        CityId = s.CityId,
        CityName = s.City.Name,
        Address = s.Address,
        ContactPhone = s.ContactPhone,
        SocialMediaAccount = s.SocialMediaAccount,
        OpenTime = s.OpenTime,
        CloseTime = s.CloseTime,
        ImageUrl = s.ImageUrl,
        Tags = s.Tags,
        UniversityId = s.UniversityId,
        UniversityName = s.University?.Name,
        WalkingMinutesToUniversity = s.WalkingMinutesToUniversity,
        PriceLevel = s.PriceLevel.ToString(),
        IsFeatured = s.IsFeatured,
        IsVerified = s.IsVerified,
        CreatedAt = DateTime.SpecifyKind(s.CreatedAt, DateTimeKind.Utc)
    };

    private static ServiceCardDto ToCard(Service s) => new()
    {
        ServiceId = s.Id,
        Name = s.Name,
        Description = s.Description,
        CategoryName = s.ServiceCategory.Name,
        CityName = s.City.Name,
        UniversityName = s.University?.Name,
        WalkingMinutesToUniversity = s.WalkingMinutesToUniversity,
        PriceLevel = s.PriceLevel.ToString(),
        ImageUrl = s.ImageUrl,
        Tags = SplitTags(s.Tags),
        OpenTime = s.OpenTime,
        CloseTime = s.CloseTime,
        ContactPhone = s.ContactPhone,
        SocialMediaAccount = s.SocialMediaAccount,
        IsFeatured = s.IsFeatured,
        IsVerified = s.IsVerified
    };
}
```

---

## 11) `Controllers/ServicesController.cs`

إذا عندك `ServicesController` أصلًا (مثلًا فيه Endpoints للأدمن) ادمج معه.

```csharp
using System.Security.Claims;
using MehwarX.DTOs.Services;
using MehwarX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MehwarX.Controllers;

[ApiController]
[Route("api/v1/services")]
public class ServicesController : ControllerBase
{
    private readonly IServiceService _services;
    public ServicesController(IServiceService services) => _services = services;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] ServiceQueryDto query) =>
        await Handle(async () => Ok(await _services.GetAllAsync(query)));

    [HttpGet("my-services")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> GetMine([FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
        await Handle(async () => Ok(await _services.GetMineAsync(ProviderId, page, pageSize)));

    [HttpPost]
    [Authorize(Roles = "Provider")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateServiceDto dto) =>
        await Handle(async () => StatusCode(201, await _services.CreateAsync(dto, ProviderId)));

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Provider")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateServiceDto dto) =>
        await Handle(async () => Ok(await _services.UpdateAsync(id, dto, ProviderId)));

    [HttpPatch("{id:int}/hide")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> Hide(int id) =>
        await Handle(async () =>
        {
            await _services.SetHiddenAsync(id, ProviderId, true);
            return Ok(new { message = "Service hidden successfully." });
        });

    [HttpPatch("{id:int}/show")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> Show(int id) =>
        await Handle(async () =>
        {
            await _services.SetHiddenAsync(id, ProviderId, false);
            return Ok(new { message = "Service is now visible." });
        });

    private int ProviderId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<IActionResult> Handle(Func<Task<IActionResult>> action)
    {
        try { return await action(); }
        catch (ServiceException ex) { return StatusCode(ex.StatusCode, new { message = ex.Message }); }
    }
}
```

---

## 12) `Program.cs`

```csharp
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<IServiceService, ServiceService>();
builder.Services.AddScoped<IImageService, CloudinaryImageService>();
```

تأكد إن `app.UseAuthentication();` قبل `app.UseAuthorization();`.

إعدادات Cloudinary (**لا ترفع المفاتيح على GitHub**):

```bash
dotnet user-secrets init
dotnet user-secrets set "Cloudinary:CloudName" "xxx"
dotnet user-secrets set "Cloudinary:ApiKey" "xxx"
dotnet user-secrets set "Cloudinary:ApiSecret" "xxx"
```

## 13) التصنيفات

`GET /api/v1/service-categories` موجود، ما بدك تعيده. فقط تأكد إنه يرجع `serviceCategoryId` و`name`.

## 14) Migration

```bash
dotnet build
dotnet ef migrations add AddServiceFields
dotnet ef database update
```

- افتح ملف الـ Migration قبل `update` وتأكد إنه ما فيه حذف أعمدة.
- إذا جدول `Services` فيه بيانات قديمة، إضافة `CityId` ممكن تفشل بسبب الـ Foreign Key (القيمة الافتراضية 0). احذف بيانات التجربة، أو أضف العمود nullable وعبّيه أولًا.

## 15) تجربة Swagger

سجّل دخول كـ Provider، وحط التوكن في **Authorize**.

| التجربة | المتوقع |
|---|---|
| `POST` مع صورة | 201 |
| `POST` بتصنيف غير موجود | 400 |
| `PUT` بدون صورة | 200 ونفس `imageUrl` |
| `PUT` على خدمة Provider ثاني | 403 |
| `PATCH /{id}/hide` | 200 وتختفي من `GET /services` |
| `PATCH /{id}/show` | 200 وترجع تظهر |
| `show` لخدمة مخفية من الأدمن | 403 |
| `hide` لـ id غير موجود | 404 |
| `GET /services?priceLevel=abc` | 400 |
| `GET /services` مع دمج فلاتر | 200 |
| `GET /my-services` | يرجع المخفية كمان |

إذا `TimeOnly` ظهرت في Swagger كـ object، أضف داخل `AddSwaggerGen`:

```csharp
c.MapType<TimeOnly>(() => new Microsoft.OpenApi.Models.OpenApiSchema { Type = "string", Format = "time" });
```

## 16) الرفع

```bash
git status          # تأكد ما في أسرار
git add .
git commit -m "Add Services APIs with filtering and provider hide/show"
git push origin backend
```

## ملاحظة للفرونت

- إذا `isHiddenByAdmin = true`: لا تعرض زر الإخفاء ولا الإظهار.
- غير هيك: حسب `isHiddenByProvider` اعرض واحد من الزرين.
