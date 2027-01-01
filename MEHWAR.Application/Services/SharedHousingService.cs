using MEHWAR.Application.DTOs.Common;
using MEHWAR.Application.DTOs.SharedHousing;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace MEHWAR.Application.Services
{
    public class SharedHousingService(ISharedHousingRepository repo) : ISharedHousingService
    {
        private const string NotFoundMessage = "الإعلان غير موجود";

        public Task<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>> GetPublicAsync(SharedHousingQuery q, int? userId, CancellationToken ct)
            => SearchAsync(q, true, null, userId, ct);

        public Task<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>> GetMineAsync(SharedHousingQuery q, int userId, CancellationToken ct)
            => SearchAsync(q, false, userId, userId, ct);

        public Task<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>> GetAllAsync(SharedHousingQuery q, CancellationToken ct)
            => SearchAsync(q, false, null, null, ct);

        private async Task<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>> SearchAsync(
            SharedHousingQuery q, bool publicOnly, int? ownerId, int? viewerId, CancellationToken ct)
        {
            var (items, total) = await repo.SearchAsync(q, publicOnly, ownerId, ct);
            return new(items.Select(x => ToSummary(x, viewerId)).ToList(), q.Page, q.PageSize, total);
        }

        public async Task<ServiceResult<SharedHousingDetails>> GetByIdAsync(int id, int? userId, bool isAdmin, CancellationToken ct)
        {
            var x = await repo.GetAsync(id, ct);
            var isPublic = x is { Status: ListingStatus.Active, IsHiddenByAdmin: false };
            if (x is null || (!isPublic && !isAdmin && x.StudentId != userId))
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.NotFound, NotFoundMessage);

            return ServiceResult<SharedHousingDetails>.Ok(ToDetails(x, userId));
        }

        public async Task<ServiceResult<SharedHousingDetails>> CreateAsync(SharedHousingRequest r, int userId, CancellationToken ct)
        {
            if (!await repo.IsStudentAsync(userId, ct))
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.Forbidden, "الإعلان متاح للطلاب فقط");
            if (await CheckLookupsAsync(r.CityId, r.UniversityId, ct) is { } error)
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.Validation, error);

            var x = new SharedHousingListing { StudentId = userId, Status = ListingStatus.Active };
            Apply(x, r);
            repo.Add(x);
            await repo.SaveAsync(ct);
            return ServiceResult<SharedHousingDetails>.Ok(ToDetails(x, userId));
        }

        public async Task<ServiceResult<SharedHousingDetails>> UpdateAsync(int id, SharedHousingRequest r, int userId, CancellationToken ct)
        {
            var x = await repo.GetAsync(id, ct);
            // نرجع 404 لغير المالك حتى ما نكشف وجود الإعلان
            if (x is null || x.StudentId != userId)
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.NotFound, NotFoundMessage);
            if (await CheckLookupsAsync(r.CityId, r.UniversityId, ct) is { } error)
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.Validation, error);

            Apply(x, r);
            x.UpdatedAt = DateTime.UtcNow;
            await repo.SaveAsync(ct);
            return ServiceResult<SharedHousingDetails>.Ok(ToDetails(x, userId));
        }

        public async Task<ServiceResult<SharedHousingDetails>> GetDraftAsync(int userId, CancellationToken ct)
        {
            var x = await repo.GetDraftAsync(userId, ct);
            return x is null
                ? ServiceResult<SharedHousingDetails>.Fail(ErrorType.NotFound, "ما في مسودة")
                : ServiceResult<SharedHousingDetails>.Ok(ToDetails(x, userId));
        }

        // مسودة وحدة لكل طالب: أول حفظ بينشئها واللي بعده بيحدّثها
        public async Task<ServiceResult<SharedHousingDetails>> SaveDraftAsync(SharedHousingDraftRequest r, int userId, CancellationToken ct)
        {
            if (!await repo.IsStudentAsync(userId, ct))
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.Forbidden, "الإعلان متاح للطلاب فقط");
            if (await CheckLookupsAsync(r.CityId, r.UniversityId, ct) is { } error)
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.Validation, error);

            var x = await repo.GetDraftAsync(userId, ct);
            if (x is null)
            {
                x = new SharedHousingListing { StudentId = userId, Status = ListingStatus.Draft };
                repo.Add(x);
            }

            x.Title = Clean(r.Title);
            x.CityId = r.CityId;
            x.UniversityId = r.UniversityId;
            x.GeneralAddress = Clean(r.GeneralAddress);
            x.DetailedAddress = Clean(r.DetailedAddress);
            x.MonthlyPrice = r.MonthlyPrice ?? 0;
            x.GenderType = r.GenderType;
            x.RoommateDescription = Clean(r.RoommateDescription);
            x.SleepsEarly = r.SleepsEarly;
            x.IsSmoker = r.IsSmoker;
            x.OtherHabits = Clean(r.OtherHabits);
            x.Major = Clean(r.Major);
            x.StudyYear = r.StudyYear;
            x.RoommatesNeeded = r.RoommatesNeeded;
            x.ContactPhone = Clean(r.ContactPhone);
            x.UpdatedAt = DateTime.UtcNow;

            await repo.SaveAsync(ct);
            return ServiceResult<SharedHousingDetails>.Ok(ToDetails(x, userId));
        }

        public async Task<ServiceResult<SharedHousingDetails>> PublishDraftAsync(int userId, CancellationToken ct)
        {
            var x = await repo.GetDraftAsync(userId, ct);
            if (x is null)
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.NotFound, "ما في مسودة");

            var full = new SharedHousingRequest
            {
                Title = x.Title ?? "",
                CityId = x.CityId,
                UniversityId = x.UniversityId,
                GeneralAddress = x.GeneralAddress ?? "",
                DetailedAddress = x.DetailedAddress ?? "",
                MonthlyPrice = x.MonthlyPrice,
                GenderType = x.GenderType,
                RoommateDescription = x.RoommateDescription ?? "",
                SleepsEarly = x.SleepsEarly,
                IsSmoker = x.IsSmoker,
                OtherHabits = x.OtherHabits,
                Major = x.Major ?? "",
                StudyYear = x.StudyYear,
                RoommatesNeeded = x.RoommatesNeeded,
                ContactPhone = x.ContactPhone ?? ""
            };

            var errors = new List<ValidationResult>();
            if (!Validator.TryValidateObject(full, new ValidationContext(full), errors, true))
                return ServiceResult<SharedHousingDetails>.Fail(ErrorType.Validation,
                    "أكمل الحقول: " + string.Join("، ", errors.SelectMany(e => e.MemberNames).Distinct()));

            x.Status = ListingStatus.Active;
            x.CreatedAt = DateTime.UtcNow;
            x.UpdatedAt = x.CreatedAt;
            await repo.SaveAsync(ct);
            return ServiceResult<SharedHousingDetails>.Ok(ToDetails(x, userId));
        }

        public Task<ServiceResult<bool>> SetOwnerHiddenAsync(int id, bool hidden, int userId, CancellationToken ct)
            => ModifyAsync(id,
                x => x.Status = hidden ? ListingStatus.Deactivated : ListingStatus.Active,
                x => x.StudentId == userId && !x.IsHiddenByAdmin &&
                     (x.Status == ListingStatus.Active || x.Status == ListingStatus.Deactivated),
                ct);

        public Task<ServiceResult<bool>> SetHiddenAsync(int id, bool hidden, CancellationToken ct)
            => ModifyAsync(id, x => x.IsHiddenByAdmin = hidden, _ => true, ct);

        public Task<ServiceResult<bool>> SetFeaturedAsync(int id, bool featured, CancellationToken ct)
            => ModifyAsync(id, x => x.IsFeatured = featured, _ => true, ct);

        private async Task<ServiceResult<bool>> ModifyAsync(
            int id, Action<SharedHousingListing> change, Func<SharedHousingListing, bool> allowed, CancellationToken ct)
        {
            var x = await repo.GetAsync(id, ct);
            if (x is null || !allowed(x))
                return ServiceResult<bool>.Fail(ErrorType.NotFound, NotFoundMessage);

            change(x);
            x.UpdatedAt = DateTime.UtcNow;
            await repo.SaveAsync(ct);
            return ServiceResult<bool>.Ok(true);
        }

        // ما بنربط الجامعة بالمدينة: ممكن الطالب يسكن بمدينة غير مدينة جامعته
        private async Task<string?> CheckLookupsAsync(int? cityId, int? universityId, CancellationToken ct)
        {
            if (cityId is { } city && !await repo.CityExistsAsync(city, ct)) return "المدينة غير موجودة";
            if (universityId is { } uni && !await repo.UniversityExistsAsync(uni, null, ct)) return "الجامعة غير موجودة";
            return null;
        }

        private static string? Clean(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

        private static void Apply(SharedHousingListing x, SharedHousingRequest r)
        {
            x.Title = r.Title.Trim();
            x.CityId = r.CityId!.Value;
            x.UniversityId = r.UniversityId!.Value;
            x.GeneralAddress = r.GeneralAddress.Trim();
            x.DetailedAddress = r.DetailedAddress.Trim();
            x.MonthlyPrice = r.MonthlyPrice!.Value;
            x.GenderType = r.GenderType!.Value;
            x.RoommateDescription = r.RoommateDescription.Trim();
            x.SleepsEarly = r.SleepsEarly!.Value;
            x.IsSmoker = r.IsSmoker!.Value;
            x.OtherHabits = Clean(r.OtherHabits);
            x.Major = r.Major.Trim();
            x.StudyYear = r.StudyYear!.Value;
            x.RoommatesNeeded = r.RoommatesNeeded!.Value;
            x.ContactPhone = r.ContactPhone.Trim();
        }

        private static SharedHousingSummary ToSummary(SharedHousingListing x, int? viewerId) => new(
            x.SharedHousingId, x.Title, x.CityId, x.UniversityId, x.GeneralAddress, x.MonthlyPrice,
            (int?)x.GenderType, x.Major, x.StudyYear, x.RoommatesNeeded, x.SleepsEarly, x.IsSmoker,
            x.Status switch { ListingStatus.Active => 1, ListingStatus.Deactivated => 2, _ => 0 },
            x.IsFeatured, x.IsHiddenByAdmin, x.StudentId == viewerId, x.CreatedAt);

        private static SharedHousingDetails ToDetails(SharedHousingListing x, int? viewerId) => new(
            ToSummary(x, viewerId),
            viewerId is null ? null : x.DetailedAddress,
            x.RoommateDescription, x.OtherHabits,
            viewerId is null ? null : x.ContactPhone,
            x.UpdatedAt);
    }
}