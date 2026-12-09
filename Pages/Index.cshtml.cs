using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Pages;

public class IndexModel : PageModel
{
    private readonly IWorkshopService _workshopService;

    public IndexModel(IWorkshopService workshopService)
    {
        _workshopService = workshopService;
    }

    public IReadOnlyList<Workshop> Workshops { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var items = await _workshopService.SearchAsync(null, null);
        Workshops = items.Take(6).ToList();
    }
}
