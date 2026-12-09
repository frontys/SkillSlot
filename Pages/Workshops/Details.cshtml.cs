using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;

namespace SkillSlot.Pages.Workshops;

public class DetailsModel : PageModel
{
    private readonly IWorkshopService _workshopService;

    public DetailsModel(IWorkshopService workshopService)
    {
        _workshopService = workshopService;
    }

    public Workshop Workshop { get; private set; } = null!;
    public IReadOnlyList<WorkshopSession> UpcomingSessions { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var workshop = await _workshopService.GetDetailsAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }

        Workshop = workshop;
        var nowUtc = DateTime.UtcNow;
        UpcomingSessions = workshop.Sessions
            .Where(s => s.StartsAtUtc > nowUtc && s.Status != SessionStatus.Completed)
            .OrderBy(s => s.StartsAtUtc)
            .ToList();

        return Page();
    }
}
