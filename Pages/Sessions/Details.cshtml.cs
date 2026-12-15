using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;

namespace SkillSlot.Pages.Sessions;

public class DetailsModel : PageModel
{
    private readonly ISessionService _sessionService;
    private readonly IBookingService _bookingService;

    public DetailsModel(ISessionService sessionService, IBookingService bookingService)
    {
        _sessionService = sessionService;
        _bookingService = bookingService;
    }

    public WorkshopSession Session { get; private set; } = null!;
    public int SessionId { get; private set; }
    public int BookedSeats { get; private set; }
    public int AvailableSeats { get; private set; }
    public bool AlreadyBooked { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var session = await _sessionService.GetDetailsAsync(id);
        if (session is null)
        {
            return NotFound();
        }

        PopulateViewData(session);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login", new { returnUrl = $"/Sessions/Details/{id}" });
        }

        var result = await _bookingService.ReserveAsync(userId, id);
        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Вы успешно записались на сеанс.";
            return RedirectToPage("/MyBookings/Index");
        }

        TempData["ErrorMessage"] = result.ErrorMessage;
        return RedirectToPage(new { id });
    }

    private void PopulateViewData(WorkshopSession session)
    {
        Session = session;
        SessionId = session.Id;
        BookedSeats = session.Bookings.Count(b => b.Status == BookingStatus.Active);
        AvailableSeats = session.Status == SessionStatus.Scheduled && session.StartsAtUtc > DateTime.UtcNow
            ? Math.Max(0, session.Capacity - BookedSeats)
            : 0;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        AlreadyBooked = !string.IsNullOrEmpty(userId)
            && session.Bookings.Any(b => b.UserId == userId && b.Status == BookingStatus.Active);
    }
}
