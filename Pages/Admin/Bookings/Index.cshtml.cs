using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Constants;
using SkillSlot.Data;
using SkillSlot.Helpers;
using SkillSlot.Models;

namespace SkillSlot.Pages.Admin.Bookings;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [BindProperty(SupportsGet = true)]
    public int? SessionId { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateOnly? Date { get; set; }

    public IReadOnlyList<WorkshopSession> Sessions { get; private set; } = [];
    public IReadOnlyList<Booking> Bookings { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Sessions = await _dbContext.WorkshopSessions
            .AsNoTracking()
            .Include(s => s.Workshop)
            .OrderByDescending(s => s.StartsAtUtc)
            .ToListAsync();

        var query = _dbContext.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.WorkshopSession)
                .ThenInclude(s => s.Workshop)
            .AsQueryable();

        if (SessionId.HasValue && SessionId.Value > 0)
        {
            query = query.Where(b => b.WorkshopSessionId == SessionId.Value);
        }

        if (Date.HasValue)
        {
            var startLocal = Date.Value.ToDateTime(TimeOnly.MinValue);
            var endLocal = Date.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            var startUtc = TimeHelper.ToUtc(startLocal);
            var endUtc = TimeHelper.ToUtc(endLocal);
            query = query.Where(b => b.WorkshopSession.StartsAtUtc >= startUtc && b.WorkshopSession.StartsAtUtc < endUtc);
        }

        Bookings = await query
            .OrderByDescending(b => b.CreatedAtUtc)
            .ToListAsync();
    }
}
