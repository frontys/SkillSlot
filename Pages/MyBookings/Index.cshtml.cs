using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;

namespace SkillSlot.Pages.MyBookings;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IBookingService _bookingService;
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(
        IBookingService bookingService,
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager)
    {
        _bookingService = bookingService;
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public ApplicationUser? CurrentUser { get; private set; }
    public IReadOnlyList<string> UserRoles { get; private set; } = [];
    public IReadOnlyList<Booking> Bookings { get; private set; } = [];
    public IReadOnlyList<Booking> UpcomingBookings { get; private set; } = [];
    public IReadOnlyList<Booking> CompletedBookings { get; private set; } = [];
    public IReadOnlyList<Booking> CancelledBookings { get; private set; } = [];
    public int TotalPracticeMinutes { get; private set; }

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        CurrentUser = await _userManager.FindByIdAsync(userId);
        if (CurrentUser is not null)
        {
            UserRoles = (await _userManager.GetRolesAsync(CurrentUser)).ToList();
        }

        Bookings = await _bookingService.GetMyBookingsAsync(userId);
        var nowUtc = DateTime.UtcNow;

        UpcomingBookings = Bookings
            .Where(b => b.Status == BookingStatus.Active
                     && b.WorkshopSession.Status != SessionStatus.Completed
                     && b.WorkshopSession.EndsAtUtc > nowUtc)
            .OrderBy(b => b.WorkshopSession.StartsAtUtc)
            .ToList();

        CompletedBookings = Bookings
            .Where(b => b.Status == BookingStatus.Active
                     && b.WorkshopSession.Status != SessionStatus.Cancelled
                     && (b.WorkshopSession.Status == SessionStatus.Completed || b.WorkshopSession.EndsAtUtc <= nowUtc))
            .OrderByDescending(b => b.WorkshopSession.StartsAtUtc)
            .ToList();

        CancelledBookings = Bookings
            .Where(b => b.Status == BookingStatus.Cancelled)
            .OrderByDescending(b => b.CancelledAtUtc ?? b.CreatedAtUtc)
            .ToList();

        TotalPracticeMinutes = CompletedBookings.Sum(b => b.WorkshopSession.Workshop.DurationMinutes);
    }

    public async Task<IActionResult> OnPostCancelAsync(int bookingId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var existing = await _dbContext.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (existing is null)
        {
            return NotFound();
        }

        if (existing.UserId != userId)
        {
            return Forbid();
        }

        var result = await _bookingService.CancelAsync(userId, bookingId);
        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Запись отменена, место освобождено.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }

        return RedirectToPage();
    }
}
