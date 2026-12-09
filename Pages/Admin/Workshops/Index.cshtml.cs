using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Constants;
using SkillSlot.Data;
using SkillSlot.Models;

namespace SkillSlot.Pages.Admin.Workshops;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IReadOnlyList<Workshop> Workshops { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Workshops = await _dbContext.Workshops
            .AsNoTracking()
            .Include(w => w.Category)
            .OrderBy(w => w.Title)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostTogglePublishAsync(int id)
    {
        var workshop = await _dbContext.Workshops.FirstOrDefaultAsync(w => w.Id == id);
        if (workshop is null)
        {
            return NotFound();
        }

        workshop.IsPublished = !workshop.IsPublished;
        await _dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = workshop.IsPublished ? "Мастер-класс опубликован." : "Мастер-класс скрыт в черновики.";
        return RedirectToPage();
    }
}
