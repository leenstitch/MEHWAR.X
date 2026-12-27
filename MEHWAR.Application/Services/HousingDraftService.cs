using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Exceptions;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using MEHWAR.Core.Interfaces.Repositories;

namespace MEHWAR.Infrastructure.Services;

public class HousingDraftService : IHousingDraftService
{
    private const int MaxImages = 12;
    private const int MaxRooms = 20;
    private const long MaxImageBytes = 5 * 1024 * 1024;
    private static readonly string[] AllowedImageTypes = { "image/jpeg", "image/png", "image/webp" };

    private readonly IHousingDraftRepository _repo;
    private readonly IImageStorageService _storage;

    public HousingDraftService(IHousingDraftRepository repo, IImageStorageService storage)
    {
        _repo = repo;
        _storage = storage;
    }

    // =============== المرحلة 1 ===============
    public async Task<DraftStatusDto> CreateAsync(int ownerId, SaveBasicsRequest req, CancellationToken ct)
    {
        await ValidateBasicsAsync(req, ct);

        var h = new HousingListing { OwnerId = ownerId, Status = ListingStatus.Draft };
        ApplyBasics(h, req);

        _repo.Add(h);
        await _repo.SaveChangesAsync(ct);

        return await BuildStatusAsync(h.HousingId, ct);
    }

    public async Task<DraftStatusDto> UpdateBasicsAsync(int ownerId, int id, SaveBasicsRequest req, CancellationToken ct)
    {
        var h = await GetEditableAsync(ownerId, id, ct);
        await ValidateBasicsAsync(req, ct);

        ApplyBasics(h, req);
        h.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);

        return await BuildStatusAsync(id, ct);
    }

    // =============== المرحلة 2 ===============
    public async Task<DraftStatusDto> SaveBuildingAsync(int ownerId, int id, SaveBuildingRequest req, CancellationToken ct)
    {
        var h = await GetEditableAsync(ownerId, id, ct);

        if (req.UnitFloorNumber >= req.BuildingFloorsCount)
            throw Invalid("unitFloorNumber", "رقم الطابق لازم يكون أقل من عدد طوابق العمارة");

        var d = await _repo.GetDetailsAsync(id, ct);
        if (d == null)
        {
            d = new HousingDetails { HousingId = id };
            _repo.AddDetails(d);
        }

        d.YearBuilt = req.YearBuilt;
        d.AreaSqm = req.AreaSqm;
        d.UnitFloorNumber = req.UnitFloorNumber;
        d.BuildingFloorsCount = req.BuildingFloorsCount;
        d.BuildingApartmentsCount = req.BuildingApartmentsCount;
        d.BathroomsCount = req.BathroomsCount;
        d.LivingRoomsCount = req.LivingRoomsCount;
        d.HasElevator = req.HasElevator;
        d.HasParking = req.HasParking;
        d.HasSecurity = req.HasSecurity;

        h.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);

        return await BuildStatusAsync(id, ct);
    }

    // =============== المرحلة 3 (استبدال كل الغرف) ===============
    public async Task<DraftStatusDto> SaveRoomsAsync(int ownerId, int id, SaveRoomsRequest req, CancellationToken ct)
    {
        var h = await GetEditableAsync(ownerId, id, ct);

        if (req.Rooms.Count > MaxRooms)
            throw Invalid("rooms", $"الحد الأقصى {MaxRooms} غرفة");

        // الإعلان المنشور لازم يضل فيه غرفة وحدة على الأقل
        if (h.Status != ListingStatus.Draft && req.Rooms.Count == 0)
            throw Invalid("rooms", "لازم يضل غرفة وحدة على الأقل بالإعلان المنشور");

        var errors = new Dictionary<string, string[]>();
        for (var i = 0; i < req.Rooms.Count; i++)
        {
            if (req.Rooms[i].AvailableSpots > req.Rooms[i].Capacity)
                errors[$"rooms[{i}].availableSpots"] = new[] { "الأماكن المتاحة لا يمكن أن تتجاوز السعة" };
        }
        if (errors.Count > 0)
            throw new HousingDraftException(400, "Validation failed", errors);

        _repo.RemoveRooms(await _repo.GetRoomsAsync(id, ct));

        _repo.AddRooms(req.Rooms.Select(r => new HousingRoom
        {
            HousingId = id,
            RoomName = r.RoomName?.Trim(),
            Capacity = r.Capacity,
            OccupiedCount = r.IsReservedAsWhole ? r.Capacity : r.Capacity - r.AvailableSpots,
            IsReservedAsWhole = r.IsReservedAsWhole,
            BedsCount = r.BedsCount,
            WardrobesCount = r.WardrobesCount,
            DesksCount = r.DesksCount,
            DeskChairsCount = r.DeskChairsCount,
            ClothesRacksCount = r.ClothesRacksCount,
            NightstandsCount = r.NightstandsCount,
            HasPrivateBathroom = r.HasPrivateBathroom,
            HasWindow = r.HasWindow,
            HasBalcony = r.HasBalcony,
            HasAC = r.HasAC,
            HasHeating = r.HasHeating,
            MonthlyPrice = r.MonthlyPrice
        }));
        h.MonthlyPrice = req.Rooms.Count == 0 ? 0 : req.Rooms.Min(r => r.MonthlyPrice);
        h.MaxMonthlyPrice = req.Rooms.Count == 0 ? 0 : req.Rooms.Max(r => r.MonthlyPrice);

        h.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);

        return await BuildStatusAsync(id, ct);
    }

    // =============== تحديث الأماكن المتاحة (تشغيلي، مسموح حتى للموثق) ===============
    public async Task<RoomDto> UpdateRoomAvailabilityAsync(int ownerId, int id, int roomId,
        UpdateRoomAvailabilityRequest req, CancellationToken ct)
    {
        await GetOwnedAsync(ownerId, id, ct);

        var rooms = await _repo.GetRoomsAsync(id, ct);
        var room = rooms.FirstOrDefault(r => r.RoomId == roomId)
            ?? throw new HousingDraftException(404, "الغرفة غير موجودة");

        if (req.AvailableSpots > room.Capacity)
            throw Invalid("availableSpots", "الأماكن المتاحة لا يمكن أن تتجاوز السعة");

        room.IsReservedAsWhole = req.IsReservedAsWhole;
        room.OccupiedCount = req.IsReservedAsWhole ? room.Capacity : room.Capacity - req.AvailableSpots;

        await _repo.SaveChangesAsync(ct);
        return MapRoom(room);
    }

    // =============== المرحلة 4 ===============
    public async Task<DraftStatusDto> SaveAmenitiesAsync(int ownerId, int id, SaveAmenitiesRequest req, CancellationToken ct)
    {
        var h = await GetEditableAsync(ownerId, id, ct);

        var ids = req.AmenityIds.Distinct().ToList();
        if (await _repo.CountExistingAmenitiesAsync(ids, ct) != ids.Count)
            throw Invalid("amenityIds", "في تجهيزات غير موجودة");

        _repo.RemoveHousingAmenities(await _repo.GetHousingAmenitiesAsync(id, ct));
        _repo.AddHousingAmenities(ids.Select(a => new HousingAmenity { HousingId = id, AmenityId = a }));

        h.Notes = string.IsNullOrWhiteSpace(req.Notes) ? null : req.Notes.Trim();
        h.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);

        return await BuildStatusAsync(id, ct);
    }

    // =============== المرحلة 5: التواصل ===============
    public async Task<DraftStatusDto> SaveContactAsync(int ownerId, int id, SaveContactRequest req, CancellationToken ct)
    {
        var h = await GetEditableAsync(ownerId, id, ct);

        var phone = req.Phone.Trim();
        h.ContactPhone = phone;
        h.UpdatedAt = DateTime.UtcNow;

        await _repo.SaveChangesAsync(ct);

        return await BuildStatusAsync(id, ct);
    }

    // =============== المرحلة 5: الصور ===============
    public async Task<List<HousingImageDto>> UploadImagesAsync(int ownerId, int id,
     IReadOnlyList<ImageUploadInput> files, CancellationToken ct)
    {
        await GetEditableAsync(ownerId, id, ct);

        if (files.Count == 0)
            throw Invalid("files", "ارفع صورة وحدة على الأقل");

        // نتحقق من كل الملفات قبل ما نرفع أي شي
        for (var i = 0; i < files.Count; i++)
        {
            var f = files[i];

            if (!AllowedImageTypes.Contains(f.ContentType))
                throw Invalid($"files[{i}]", $"نوع الصورة غير مدعوم ({f.FileName}). jpg وpng وwebp فقط");

            if (f.Length <= 0 || f.Length > MaxImageBytes)
                throw Invalid($"files[{i}]", $"حجم الصورة ({f.FileName}) لازم يكون أقل من 5MB");
        }

        var existing = await _repo.GetImagesAsync(id, ct);
        if (existing.Count + files.Count > MaxImages)
            throw Invalid("files",
                $"الحد الأقصى {MaxImages} صورة. عندك {existing.Count} وبدك تضيف {files.Count}");

        // رفع متوازي على Cloudinary
        var tasks = files
            .Select(f => _storage.UploadAsync(f.Stream, f.FileName, $"housing/{id}", ct))
            .ToList();

        try
        {
            await Task.WhenAll(tasks);
        }
        catch
        {
            // إذا فشلت وحدة، نحذف اللي انرفع من هالدفعة عشان ما تضل صور يتيمة
            foreach (var t in tasks.Where(t => t.IsCompletedSuccessfully))
                await _storage.DeleteAsync(t.Result.PublicId, CancellationToken.None);
            throw;
        }

        var nextOrder = existing.Count == 0 ? 0 : existing.Max(i => i.DisplayOrder) + 1;
        var hasCover = existing.Any(i => i.IsCover);

        var images = new List<HousingImage>();
        for (var i = 0; i < tasks.Count; i++)
        {
            var (url, publicId) = tasks[i].Result;

            images.Add(new HousingImage
            {
                HousingId = id,
                ImageUrl = url,
                PublicId = publicId,
                DisplayOrder = nextOrder + i,
                IsCover = !hasCover && i == 0      // أول صورة بتصير الغلاف إذا ما في غلاف
            });
        }

        try
        {
            foreach (var img in images) _repo.AddImage(img);
            await _repo.SaveChangesAsync(ct);
        }
        catch
        {
            foreach (var img in images)
                await _storage.DeleteAsync(img.PublicId, CancellationToken.None);
            throw;
        }

        return images.Select(i => new HousingImageDto
        {
            ImageId = i.ImageId,
            ImageUrl = i.ImageUrl,
            IsCover = i.IsCover,
            DisplayOrder = i.DisplayOrder
        }).ToList();
    }

    public async Task<DraftStatusDto> DeleteImageAsync(int ownerId, int id, int imageId, CancellationToken ct)
    {
        var h = await GetEditableAsync(ownerId, id, ct);

        var images = await _repo.GetImagesAsync(id, ct);
        var image = images.FirstOrDefault(i => i.ImageId == imageId)
            ?? throw new HousingDraftException(404, "الصورة غير موجودة");

        // الإعلان المنشور لازم يضل فيه صورة وحدة على الأقل
        if (h.Status != ListingStatus.Draft && images.Count == 1)
            throw Invalid("imageId", "لازم يضل صورة وحدة على الأقل بالإعلان المنشور");

        _repo.RemoveImage(image);

        if (image.IsCover)
        {
            var next = images.Where(i => i.ImageId != imageId).OrderBy(i => i.DisplayOrder).FirstOrDefault();
            if (next != null) next.IsCover = true;
        }

        await _repo.SaveChangesAsync(ct);
        await _storage.DeleteAsync(image.PublicId, ct);

        return await BuildStatusAsync(id, ct);
    }

    public async Task<DraftStatusDto> ReorderImagesAsync(int ownerId, int id, ReorderImagesRequest req, CancellationToken ct)
    {
        await GetEditableAsync(ownerId, id, ct);

        var images = await _repo.GetImagesAsync(id, ct);

        var sameSet = req.ImageIds.Count == images.Count
            && req.ImageIds.OrderBy(x => x).SequenceEqual(images.Select(i => i.ImageId).OrderBy(x => x));
        if (!sameSet)
            throw Invalid("imageIds", "قائمة الصور لازم تحتوي كل صور السكن بالضبط");
        if (!req.ImageIds.Contains(req.CoverImageId))
            throw Invalid("coverImageId", "صورة الغلاف لازم تكون من الصور المرفوعة");

        for (var i = 0; i < req.ImageIds.Count; i++)
        {
            var img = images.First(x => x.ImageId == req.ImageIds[i]);
            img.DisplayOrder = i;
            img.IsCover = img.ImageId == req.CoverImageId;
        }

        await _repo.SaveChangesAsync(ct);
        return await BuildStatusAsync(id, ct);
    }

    // =============== النشر (للمسودة فقط) ===============
    public async Task<DraftStatusDto> SubmitAsync(int ownerId, int id, CancellationToken ct)
    {
        var h = await GetOwnedAsync(ownerId, id, ct);

        if (h.Status != ListingStatus.Draft)
            throw new HousingDraftException(409, "الإعلان منشور مسبقاً");

        var status = await BuildStatusAsync(id, ct);

        var errors = new Dictionary<string, string[]>();
        if (!status.BuildingDone) errors["building"] = new[] { "أكمل مرحلة العمارة" };
        if (!status.RoomsDone) errors["rooms"] = new[] { "أضف غرفة واحدة على الأقل" };
        if (!status.ImagesDone) errors["images"] = new[] { "ارفع صورة واحدة على الأقل مع تحديد صورة الغلاف" };
        if (!status.ContactDone) errors["contact"] = new[] { "أدخل رقم الواتساب" };

        if (errors.Count > 0)
            throw new HousingDraftException(400, "الإعلان غير مكتمل", errors);

        // لو بدكم مراجعة أدمن: غيّر السطر لـ PendingReview (بعد ما تضيفه للـ enum)
        h.Status = ListingStatus.Active;
        h.CreatedAt = DateTime.UtcNow;   // عشان يطلع الأحدث بالـ featured
        h.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);

        return await BuildStatusAsync(id, ct);
    }

    // =============== قراءة المسودة / السكن ===============
    public async Task<HousingDraftDto> GetDraftAsync(int ownerId, int id, CancellationToken ct)
    {
        var h = await _repo.GetFullAsync(id, ownerId, ct)
            ?? throw new HousingDraftException(404, "السكن غير موجود");

        return new HousingDraftDto
        {
            HousingId = h.HousingId,
            Status = h.Status.ToString(),
            Basics = new SaveBasicsRequest
            {
                Title = h.Title,
                CityId = h.CityId,
                UniversityId = h.UniversityId,
                HousingTypeId = h.HousingTypeId,
                GeneralAddress = h.GeneralAddress,
                WalkingMinutesToUniversity = h.WalkingMinutesToUniversity,
                GenderType = h.GenderType,
                IsFurnished = h.IsFurnished,
                
                AvailableFrom = h.AvailableFrom,
                IncludesBills = h.IncludesBills,
                IncludesInternet = h.IncludesInternet,
                IncludesWater = h.IncludesWater,
                IncludesHeating = h.IncludesHeating
            },
            Building = h.Details == null ? null : new SaveBuildingRequest
            {
                YearBuilt = h.Details.YearBuilt,
                AreaSqm = h.Details.AreaSqm ?? 0,
                UnitFloorNumber = h.Details.UnitFloorNumber,
                BuildingFloorsCount = h.Details.BuildingFloorsCount,
                BuildingApartmentsCount = h.Details.BuildingApartmentsCount,
                BathroomsCount = h.Details.BathroomsCount,
                LivingRoomsCount = h.Details.LivingRoomsCount,
                HasElevator = h.Details.HasElevator,
                HasParking = h.Details.HasParking,
                HasSecurity = h.Details.HasSecurity
            },
            Rooms = h.Rooms.OrderBy(r => r.RoomId).Select(MapRoom).ToList(),
            AmenityIds = h.HousingAmenities.Select(a => a.AmenityId).ToList(),
            Notes = h.Notes,
            Images = h.Images.OrderBy(i => i.DisplayOrder).Select(i => new HousingImageDto
            {
                ImageId = i.ImageId,
                ImageUrl = i.ImageUrl,
                IsCover = i.IsCover,
                DisplayOrder = i.DisplayOrder
            }).ToList(),
            ContactPhone = h.ContactPhone,
            Progress = await BuildStatusAsync(id, ct)
        };
    }

    // آخر مسودة للمستخدم (للاستكمال بعد انقطاع الكهربا أو النت)
    public async Task<HousingDraftDto?> GetCurrentDraftAsync(int ownerId, CancellationToken ct)
    {
        var id = await _repo.GetLatestDraftIdAsync(ownerId, ct);
        return id is null ? null : await GetDraftAsync(ownerId, id.Value, ct);
    }
    // =============== إخفاء / إظهار الإعلان (مسموح حتى للموثق) ===============
    public async Task<HousingVisibilityDto> SetVisibilityAsync(
        int ownerId, int id, bool isVisible, CancellationToken ct)
    {
        var h = await GetOwnedAsync(ownerId, id, ct);

        if (h.Status == ListingStatus.Draft)
            throw new HousingDraftException(409, "الإعلان لسا مسودة، انشره أول");

        h.Status = isVisible ? ListingStatus.Active : ListingStatus.Deactivated;
        h.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);

        return new HousingVisibilityDto
        {
            HousingId = h.HousingId,
            Status = h.Status,
            IsHiddenByAdmin = h.IsHiddenByAdmin
        };
    }
    // =============== Helpers ===============

    // السكن لازم يكون للمستخدم (404 إذا لا، عشان ما نكشف وجوده)
    private async Task<HousingListing> GetOwnedAsync(int ownerId, int id, CancellationToken ct)
    {
        var h = await _repo.GetByIdAsync(id, ct);

        if (h == null || h.OwnerId != ownerId)
            throw new HousingDraftException(404, "السكن غير موجود");

        return h;
    }

    // للتعديل: المسودة دايماً مسموحة، والمنشور مسموح بس إذا مش موثق
    private async Task<HousingListing> GetEditableAsync(int ownerId, int id, CancellationToken ct)
    {
        var h = await GetOwnedAsync(ownerId, id, ct);

        if (h.Status != ListingStatus.Draft && h.IsVerified)
            throw new HousingDraftException(403, "لا يمكن تعديل إعلان موثق");

        return h;
    }

    private async Task ValidateBasicsAsync(SaveBasicsRequest req, CancellationToken ct)
    {
        if (!await _repo.CityExistsAsync(req.CityId, ct))
            throw Invalid("cityId", "المدينة غير موجودة");
        if (!await _repo.UniversityExistsAsync(req.UniversityId, req.CityId, ct))
            throw Invalid("universityId", "الجامعة غير موجودة");
        if (!await _repo.HousingTypeExistsAsync(req.HousingTypeId, ct))
            throw Invalid("housingTypeId", "نوع السكن غير موجود");
    }

    private static void ApplyBasics(HousingListing h, SaveBasicsRequest r)
    {
        h.Title = r.Title.Trim();
        h.CityId = r.CityId;
        h.UniversityId = r.UniversityId;
        h.HousingTypeId = r.HousingTypeId;
        h.GeneralAddress = r.GeneralAddress.Trim();
        h.WalkingMinutesToUniversity = r.WalkingMinutesToUniversity;
        h.GenderType = r.GenderType;
        h.IsFurnished = r.IsFurnished;
        h.AvailableFrom = r.AvailableFrom;
        h.IncludesBills = r.IncludesBills;
        h.IncludesInternet = r.IncludesInternet;
        h.IncludesWater = r.IncludesWater;
        h.IncludesHeating = r.IncludesHeating;
    }

    private static RoomDto MapRoom(HousingRoom r) => new()
    {
        RoomId = r.RoomId,
        RoomName = r.RoomName,
        Capacity = r.Capacity,
        AvailableSpots = r.AvailableSpots,
        IsReservedAsWhole = r.IsReservedAsWhole,
        BedsCount = r.BedsCount,
        WardrobesCount = r.WardrobesCount,
        DesksCount = r.DesksCount,
        DeskChairsCount = r.DeskChairsCount,
        ClothesRacksCount = r.ClothesRacksCount,
        NightstandsCount = r.NightstandsCount,
        HasPrivateBathroom = r.HasPrivateBathroom,
        HasWindow = r.HasWindow,
        HasBalcony = r.HasBalcony,
        HasAC = r.HasAC,
        HasHeating = r.HasHeating,
        MonthlyPrice = r.MonthlyPrice
    };

    private async Task<DraftStatusDto> BuildStatusAsync(int id, CancellationToken ct)
    {
        var s = await _repo.GetProgressAsync(id, ct)
            ?? throw new HousingDraftException(404, "السكن غير موجود");

        var imagesDone = s.ImagesCount > 0 && s.HasCover;

        return new DraftStatusDto
        {
            HousingId = s.HousingId,
            Status = s.Status.ToString(),
            BasicsDone = true,
            BuildingDone = s.HasDetails,
            RoomsDone = s.RoomsCount > 0,
            AmenitiesDone = s.AmenitiesCount > 0 || s.HasNotes,
            ImagesDone = imagesDone,
            ContactDone = s.HasPhone,
            CanSubmit = s.HasDetails && s.RoomsCount > 0 && imagesDone && s.HasPhone
        };
    }

    private static HousingDraftException Invalid(string field, string message)
        => new(400, "Validation failed", new Dictionary<string, string[]> { [field] = new[] { message } });
}