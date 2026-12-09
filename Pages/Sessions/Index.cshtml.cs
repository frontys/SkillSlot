using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Pages.Sessions;

public class IndexModel : PageModel
{
    private readonly ISessionService _sessionService;
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(ISessionService sessionService, ApplicationDbContext dbContext)
    {
        _sessionService = sessionService;
        _dbContext = dbContext;
    }

    [BindProperty(SupportsGet = true)]
    public int? WorkshopId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? TrainerId { get; set; }

    public IReadOnlyList<WorkshopSession> Sessions { get; private set; } = [];
    public IReadOnlyList<Workshop> Workshops { get; private set; } = [];
    public IReadOnlyList<Trainer> Trainers { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Workshops = await _dbContext.Workshops
            .AsNoTracking()
            .Where(w => w.IsPublished)
            .OrderBy(w => w.Title)
            .ToListAsync();

        Trainers = await _dbContext.Trainers
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.FullName)
            .ToListAsync();

        Sessions = await _sessionService.GetUpcomingAsync(WorkshopId, TrainerId);
    }
}
