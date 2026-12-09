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
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(IWorkshopService workshopService, ApplicationDbContext dbContext)
    {
        _workshopService = workshopService;
        _dbContext = dbContext;
    }

    [BindProperty(SupportsGet = true)]
    public string? SearchText { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public IReadOnlyList<WorkshopCategory> Categories { get; private set; } = [];
    public IReadOnlyList<Workshop> Workshops { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Categories = await _dbContext.WorkshopCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        Workshops = await _workshopService.SearchAsync(SearchText, CategoryId);
    }
}
