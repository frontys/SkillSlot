using SkillSlot.InputModels;
using SkillSlot.Models;
using SkillSlot.Models.Results;

namespace SkillSlot.Interfaces;

public interface IWorkshopService
{
    Task<IReadOnlyList<Workshop>> SearchAsync(string? searchText, int? categoryId);
    Task<Workshop?> GetDetailsAsync(int workshopId);
    Task<OperationResult> CreateAsync(WorkshopInputModel inputModel);
}
