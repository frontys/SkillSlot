using SkillSlot.Models;
using SkillSlot.Models.Results;
namespace SkillSlot.Interfaces;
public interface IWorkshopService
{
    Task<IReadOnlyList<Workshop>> SearchAsync(string? searchText, int? categoryId);
    Task<Workshop?> GetDetailsAsync(int workshopId);
}
