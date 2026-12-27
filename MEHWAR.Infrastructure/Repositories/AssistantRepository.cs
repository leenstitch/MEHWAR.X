using MEHWAR.Application.DTOs.Assistant;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Core.Entities;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MEHWAR.Infrastructure.Repositories;

public class AssistantRepository(ApplicationDbContext db) : IAssistantRepository
{
    public Task<List<UniversityOptionDto>> GetUniversitiesAsync(CancellationToken cancellationToken = default)
        => db.Universities.AsNoTracking()
            .OrderBy(u => u.Name)
            .Select(u => new UniversityOptionDto(u.UniversityId, u.Name))
            .ToListAsync(cancellationToken);

    public Task<List<AmenityOptionDto>> GetAmenitiesAsync(CancellationToken cancellationToken = default)
        => db.Amenities.AsNoTracking()
            .Select(a => new AmenityOptionDto(a.AmenityId, a.Name))
            .ToListAsync(cancellationToken);

    public async Task SaveSearchLogAsync(HousingSearchLog log, CancellationToken cancellationToken = default)
    {
        var old = await db.HousingSearchLogs
            .Include(x => x.Results)
            .FirstOrDefaultAsync(x => x.ConversationId == log.ConversationId, cancellationToken);

        if (old is not null) db.HousingSearchLogs.Remove(old);
        if (old is not null) await db.SaveChangesAsync(cancellationToken);

        db.HousingSearchLogs.Add(log);
        await db.SaveChangesAsync(cancellationToken);
    }
}