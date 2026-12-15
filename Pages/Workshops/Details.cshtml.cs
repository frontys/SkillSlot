using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;

namespace SkillSlot.Pages.Workshops;

public class DetailsModel : PageModel
{
    private readonly IWorkshopService _workshopService;
    private readonly IBookingService _bookingService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public DetailsModel(
        IWorkshopService workshopService,
        IBookingService bookingService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _workshopService = workshopService;
        _bookingService = bookingService;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public Workshop Workshop { get; private set; } = null!;
    public IReadOnlyList<WorkshopSession> UpcomingSessions { get; private set; } = [];
    public HashSet<int> BookedSessionIds { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var workshop = await _workshopService.GetDetailsAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }

        Workshop = workshop;
        var nowUtc = DateTime.UtcNow;
        UpcomingSessions = workshop.Sessions
            .Where(s => s.StartsAtUtc > nowUtc && s.Status != SessionStatus.Completed)
            .OrderBy(s => s.StartsAtUtc)
            .ToList();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            BookedSessionIds = UpcomingSessions
                .Where(s => s.Bookings.Any(b => b.UserId == userId && b.Status == BookingStatus.Active))
                .Select(s => s.Id)
                .ToHashSet();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostReserveAsync(int id, int sessionId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login", new { returnUrl = $"/Workshops/Details/{id}" });
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            await _signInManager.SignOutAsync();
            TempData["ErrorMessage"] = "Сессия устарела. Войдите в аккаунт или зарегистрируйтесь заново.";
            return RedirectToPage("/Account/Login", new { returnUrl = $"/Workshops/Details/{id}" });
        }

        var result = await _bookingService.ReserveAsync(userId, sessionId);
        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Вы успешно записались на сеанс.";
            return RedirectToPage(new { id });
        }

        TempData["ErrorMessage"] = result.ErrorMessage;
        return RedirectToPage(new { id });
    }
}
