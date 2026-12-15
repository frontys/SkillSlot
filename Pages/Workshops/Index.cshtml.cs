using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Pages.Workshops;

public class IndexModel : PageModel
{
    private readonly IWorkshopService _workshopService;
    private readonly ISessionService _sessionService;
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(
        IWorkshopService workshopService,
        ISessionService sessionService,
        ApplicationDbContext dbContext)
    {
        _workshopService = workshopService;
        _sessionService = sessionService;
        _dbContext = dbContext;
    }

    [BindProperty(SupportsGet = true)]
    public string? SearchText { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Tab { get; set; }

    public IReadOnlyList<WorkshopCategory> Categories { get; private set; } = [];
    public IReadOnlyList<Workshop> Workshops { get; private set; } = [];
    public IReadOnlyList<WorkshopSession> UpcomingSessions { get; private set; } = [];
    public IReadOnlyList<Trainer> Trainers { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Categories = await _dbContext.WorkshopCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        Workshops = await _workshopService.SearchAsync(SearchText, CategoryId);
        UpcomingSessions = await _sessionService.GetUpcomingAsync(null, null);
        Trainers = await _dbContext.Trainers
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.FullName)
            .ToListAsync();
    }
}
