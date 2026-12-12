using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Services;
public class SessionService(ApplicationDbContext db) : ISessionService
{
    public async Task<IReadOnlyList<WorkshopSession>> GetUpcomingAsync(int? workshopId, int? trainerId)
    {
        var query = db.WorkshopSessions.AsNoTracking().Include(x => x.Workshop).Include(x => x.Trainer)
            .Where(x => x.Status == SessionStatus.Scheduled && x.StartsAtUtc > DateTime.UtcNow);
        if (workshopId.HasValue) query = query.Where(x => x.WorkshopId == workshopId.Value);
        if (trainerId.HasValue) query = query.Where(x => x.TrainerId == trainerId.Value);
        return await query.OrderBy(x => x.StartsAtUtc).ToListAsync();
    }

    public Task<WorkshopSession?> GetDetailsAsync(int sessionId) =>
        db.WorkshopSessions.AsNoTracking().Include(x => x.Workshop).Include(x => x.Trainer)
            .FirstOrDefaultAsync(x => x.Id == sessionId);
}
