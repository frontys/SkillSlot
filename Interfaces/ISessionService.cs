using SkillSlot.Models;
namespace SkillSlot.Interfaces;
public interface ISessionService
{
    Task<IReadOnlyList<WorkshopSession>> GetUpcomingAsync(int? workshopId, int? trainerId);
    Task<WorkshopSession?> GetDetailsAsync(int sessionId);
}
