using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;

namespace SkillSlot.Pages.Sessions;

public class DetailsModel : PageModel
{
    private readonly ISessionService _sessionService;

    public DetailsModel(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public WorkshopSession Session { get; private set; } = null!;
    public int SessionId { get; private set; }
    public int BookedSeats { get; private set; }
    public int AvailableSeats { get; private set; }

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
        if (!(User.Identity?.IsAuthenticated ?? false))
        {
            return RedirectToPage("/Account/Login", new { returnUrl = $"/Sessions/Details/{id}" });
        }

        var session = await _sessionService.GetDetailsAsync(id);
        if (session is null)
        {
            return NotFound();
        }

        PopulateViewData(session);
        TempData["ErrorMessage"] = "Модуль бронирований (BookingService) будет подключён на следующем этапе.";
        return RedirectToPage(new { id });
    }

    private void PopulateViewData(WorkshopSession session)
    {
        Session = session;
        SessionId = session.Id;
        BookedSeats = session.Bookings.Count(b => b.Status == BookingStatus.Active);
        AvailableSeats = Math.Max(0, session.Capacity - BookedSeats);
    }
}
