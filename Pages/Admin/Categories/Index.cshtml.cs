using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Constants;
using SkillSlot.Data;
using SkillSlot.Models;

namespace SkillSlot.Pages.Admin.Categories;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [BindProperty]
    [Required(ErrorMessage = "Введите название категории.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "От 2 до 60 символов.")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    [StringLength(250, ErrorMessage = "До 250 символов.")]
    public string? Description { get; set; }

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

        var trimmedName = Name.Trim();
        var exists = await _dbContext.WorkshopCategories
            .AnyAsync(c => c.Name.ToLower() == trimmedName.ToLower());

        if (exists)
        {
            ModelState.AddModelError(nameof(Name), "Категория с таким названием уже существует.");
            await LoadCategoriesAsync();
            return Page();
        }

        _dbContext.WorkshopCategories.Add(new WorkshopCategory
        {
            Name = trimmedName,
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim()
        });
        await _dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Категория добавлена.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var category = await _dbContext.WorkshopCategories
            .Include(c => c.Workshops)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        if (category.Workshops.Count > 0)
        {
            TempData["ErrorMessage"] = "Нельзя удалить категорию, в которой есть мастер-классы.";
            return RedirectToPage();
        }

        _dbContext.WorkshopCategories.Remove(category);
        await _dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Категория удалена.";
        return RedirectToPage();
    }

    private async Task LoadCategoriesAsync()
    {
        Categories = await _dbContext.WorkshopCategories
            .AsNoTracking()
            .Include(c => c.Workshops)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
