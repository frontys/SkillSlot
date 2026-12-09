using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Constants;
using SkillSlot.Data;
using SkillSlot.InputModels;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Pages.Admin.Workshops;

[Authorize(Roles = RoleNames.Admin)]
public class CreateModel : PageModel
{
    private readonly IWorkshopService _workshopService;
    private readonly ApplicationDbContext _dbContext;

    public CreateModel(IWorkshopService workshopService, ApplicationDbContext dbContext)
    {
        _workshopService = workshopService;
        _dbContext = dbContext;
    }

    [BindProperty]
    public WorkshopInputModel Input { get; set; } = new();

    public IReadOnlyList<WorkshopCategory> Categories { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadCategoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        var result = await _workshopService.CreateAsync(Input);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            await LoadCategoriesAsync();
            return Page();
        }

        TempData["SuccessMessage"] = "Мастер-класс создан.";
        return RedirectToPage("/Admin/Workshops/Index");
    }

    private async Task LoadCategoriesAsync()
    {
        Categories = await _dbContext.WorkshopCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
