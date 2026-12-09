using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Constants;
using SkillSlot.Data;
using SkillSlot.Models;

namespace SkillSlot.Pages.Admin.Trainers;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [BindProperty]
    [Required(ErrorMessage = "Введите имя преподавателя.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "От 2 до 100 символов.")]
    public string FullName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Укажите специализацию.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "От 5 до 120 символов.")]
    public string Specialization { get; set; } = string.Empty;

    public IReadOnlyList<Trainer> Trainers { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadTrainersAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadTrainersAsync();
            return Page();
        }

        _dbContext.Trainers.Add(new Trainer
        {
            FullName = FullName.Trim(),
            Specialization = Specialization.Trim(),
            IsActive = true
        });
        await _dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Преподаватель добавлен.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleAsync(int id)
    {
        var trainer = await _dbContext.Trainers.FirstOrDefaultAsync(t => t.Id == id);
        if (trainer is null)
        {
            return NotFound();
        }

        trainer.IsActive = !trainer.IsActive;
        await _dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = trainer.IsActive ? "Преподаватель активирован." : "Преподаватель отключён.";
        return RedirectToPage();
    }

    private async Task LoadTrainersAsync()
    {
        Trainers = await _dbContext.Trainers
            .AsNoTracking()
            .OrderBy(t => t.FullName)
            .ToListAsync();
    }
}
