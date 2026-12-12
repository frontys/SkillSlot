using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using System.Security.Claims;
namespace SkillSlot.Pages.Sessions;
public class DetailsModel(ISessionService sessions, IBookingService bookings) : PageModel
{
    public WorkshopSession? Session { get; set; }
    public int AvailableSeats { get; set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        Session = await sessions.GetDetailsAsync(id);
        if(Session is null) return NotFound();
        AvailableSeats = await bookings.GetAvailableSeatsAsync(id);
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        if(!User.Identity?.IsAuthenticated ?? true) return Challenge();
        var result = await bookings.ReserveAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, id);
        TempData["Message"] = result.IsSuccess ? "Вы успешно записаны на мастер-класс." : result.ErrorMessage;
        return RedirectToPage(new { id });
    }
}
