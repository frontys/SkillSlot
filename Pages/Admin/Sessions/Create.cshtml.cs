using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Constants;
using SkillSlot.Data;
using SkillSlot.Helpers;
using SkillSlot.InputModels;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Pages.Admin.Sessions;

[Authorize(Roles = RoleNames.Admin)]
public class CreateModel : PageModel
{
    private readonly ISessionService _sessionService;
    private readonly ApplicationDbContext _dbContext;

    public CreateModel(ISessionService sessionService, ApplicationDbContext dbContext)
    {
        _sessionService = sessionService;
        _dbContext = dbContext;
    }

    [BindProperty]
    public SessionInputModel Input { get; set; } = new()
    {
        StartsAtLocal = TimeHelper.ToLocal(DateTime.UtcNow.AddDays(1)).Date.AddHours(16),
        Capacity = 15
    };

    public IReadOnlyList<Workshop> Workshops { get; private set; } = [];
    public IReadOnlyList<Trainer> Trainers { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        var result = await _sessionService.CreateAsync(Input);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            await LoadOptionsAsync();
            return Page();
        }

        TempData["SuccessMessage"] = "Сеанс создан.";
        return RedirectToPage("/Admin/Sessions/Index");
    }

    private async Task LoadOptionsAsync()
    {
        Workshops = await _dbContext.Workshops
            .AsNoTracking()
            .OrderBy(w => w.Title)
            .ToListAsync();

        Trainers = await _dbContext.Trainers
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.FullName)
            .ToListAsync();
    }
}
