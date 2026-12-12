using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Services;
public class WorkshopService(ApplicationDbContext db) : IWorkshopService
{
    public async Task<IReadOnlyList<Workshop>> SearchAsync(string? searchText, int? categoryId)
    {
        var query = db.Workshops.AsNoTracking().Include(x => x.Category).Where(x => x.IsPublished);
        if (!string.IsNullOrWhiteSpace(searchText))
            query = query.Where(x => x.Title.Contains(searchText));
        if (categoryId.HasValue) query = query.Where(x => x.WorkshopCategoryId == categoryId.Value);
        return await query.OrderBy(x => x.Title).ToListAsync();
    }

    public Task<Workshop?> GetDetailsAsync(int workshopId) =>
        db.Workshops.AsNoTracking().Include(x => x.Category)
            .Include(x => x.Sessions).ThenInclude(x => x.Trainer)
            .FirstOrDefaultAsync(x => x.Id == workshopId && x.IsPublished);
}
