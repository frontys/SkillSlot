using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;
namespace SkillSlot.Pages.Sessions;
public class IndexModel(ISessionService sessions, IBookingService bookings) : PageModel
{
    public IReadOnlyList<WorkshopSession> Sessions { get; set; } = [];
    public async Task OnGetAsync() => Sessions = await sessions.GetUpcomingAsync(null,null);
    public Task<int> Available(int id) => bookings.GetAvailableSeatsAsync(id);
}
