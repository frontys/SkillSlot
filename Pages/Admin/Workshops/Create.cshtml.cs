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

namespace SkillSlot.Pages.Admin.Workshops;

[Authorize(Roles = RoleNames.Admin)]
public class CreateModel : PageModel
{
    private readonly IWorkshopService _workshopService;
    private readonly ISessionService _sessionService;
    private readonly ApplicationDbContext _dbContext;

    public CreateModel(
        IWorkshopService workshopService,
        ISessionService sessionService,
        ApplicationDbContext dbContext)
    {
        _workshopService = workshopService;
        _sessionService = sessionService;
        _dbContext = dbContext;
    }

    [BindProperty]
    public WorkshopInputModel Input { get; set; } = new();

    [BindProperty]
    public bool CreateFirstSession { get; set; } = true;

    [BindProperty]
    public int FirstTrainerId { get; set; }

    [BindProperty]
    public DateTime FirstStartsAtLocal { get; set; }

    [BindProperty]
    public string FirstRoomName { get; set; } = string.Empty;

    [BindProperty]
    public int FirstCapacity { get; set; } = 15;

    public IReadOnlyList<WorkshopCategory> Categories { get; private set; } = [];
    public IReadOnlyList<Trainer> Trainers { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var tomorrowLocal = TimeHelper.ToLocal(DateTime.UtcNow).Date.AddDays(1).AddHours(16);
        FirstStartsAtLocal = tomorrowLocal;
        await LoadLookupsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (CreateFirstSession)
        {
            if (FirstTrainerId < 1)
            {
                ModelState.AddModelError(nameof(FirstTrainerId), "Выберите преподавателя.");
            }
            if (string.IsNullOrWhiteSpace(FirstRoomName) || FirstRoomName.Trim().Length < 3 || FirstRoomName.Trim().Length > 80)
            {
                ModelState.AddModelError(nameof(FirstRoomName), "Название аудитории должно быть от 3 до 80 символов.");
            }
            if (FirstCapacity < 1 || FirstCapacity > 30)
            {
                ModelState.AddModelError(nameof(FirstCapacity), "Вместимость должна быть от 1 до 30 мест.");
            }
            if (TimeHelper.ToUtc(FirstStartsAtLocal) <= DateTime.UtcNow)
            {
                ModelState.AddModelError(nameof(FirstStartsAtLocal), "Дата и время начала должны быть в будущем.");
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync();
            return Page();
        }

        var result = await _workshopService.CreateAsync(Input);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            await LoadLookupsAsync();
            return Page();
        }

        if (CreateFirstSession)
        {
            var createdWorkshop = await _dbContext.Workshops
                .AsNoTracking()
                .OrderByDescending(w => w.Id)
                .FirstOrDefaultAsync(w => w.Title == Input.Title.Trim());

            if (createdWorkshop is not null)
            {
                var sessionResult = await _sessionService.CreateAsync(new SessionInputModel
                {
                    WorkshopId = createdWorkshop.Id,
                    TrainerId = FirstTrainerId,
                    StartsAtLocal = FirstStartsAtLocal,
                    Capacity = FirstCapacity,
                    RoomName = FirstRoomName.Trim()
                });

                if (!sessionResult.IsSuccess)
                {
                    TempData["ErrorMessage"] = $"Мастер-класс создан, но первый сеанс не добавлен: {sessionResult.ErrorMessage}";
                    return RedirectToPage("/Admin/Sessions/Create");
                }

                TempData["SuccessMessage"] = "Мастер-класс и первый сеанс успешно созданы.";
                return RedirectToPage("/Admin/Workshops/Index");
            }
        }

        TempData["SuccessMessage"] = "Мастер-класс создан.";
        return RedirectToPage("/Admin/Workshops/Index");
    }

    private async Task LoadLookupsAsync()
    {
        Categories = await _dbContext.WorkshopCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        Trainers = await _dbContext.Trainers
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.FullName)
            .ToListAsync();
    }
}
