using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Pages;

public class IndexModel : PageModel
{
    private readonly ISessionService _sessionService;

    public IndexModel(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public IReadOnlyList<WorkshopSession> UpcomingSessions { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var sessions = await _sessionService.GetUpcomingAsync(null, null);
        UpcomingSessions = sessions.Take(6).ToList();
    }
}
