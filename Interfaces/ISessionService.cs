using SkillSlot.InputModels;
using SkillSlot.Models;
using SkillSlot.Models.Results;

namespace SkillSlot.Interfaces;

public interface ISessionService
{
    Task<IReadOnlyList<WorkshopSession>> GetUpcomingAsync(int? workshopId, int? trainerId);
    Task<WorkshopSession?> GetDetailsAsync(int sessionId);
    Task<OperationResult> CreateAsync(SessionInputModel inputModel);
    Task<OperationResult> CancelSessionAsync(int sessionId);
}
