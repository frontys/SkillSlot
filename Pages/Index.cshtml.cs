using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;
namespace SkillSlot.Pages;
public class IndexModel(ISessionService sessions) : PageModel
{
    public IReadOnlyList<WorkshopSession> Sessions { get; set; } = [];
    public async Task OnGetAsync() => Sessions = (await sessions.GetUpcomingAsync(null, null)).Take(3).ToList();
}
