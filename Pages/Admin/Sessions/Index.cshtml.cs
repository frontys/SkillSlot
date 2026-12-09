using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Constants;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;

namespace SkillSlot.Pages.Admin.Sessions;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ISessionService _sessionService;

    public IndexModel(ApplicationDbContext dbContext, ISessionService sessionService)
    {
        _dbContext = dbContext;
        _sessionService = sessionService;
    }

    public IReadOnlyList<WorkshopSession> Sessions { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Sessions = await _dbContext.WorkshopSessions
            .AsNoTracking()
            .Include(s => s.Workshop)
            .Include(s => s.Trainer)
            .Include(s => s.Bookings.Where(b => b.Status == BookingStatus.Active))
            .OrderByDescending(s => s.StartsAtUtc)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCancelAsync(int sessionId)
    {
        var result = await _sessionService.CancelSessionAsync(sessionId);
        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Сеанс отменён.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }

        return RedirectToPage();
    }
}
