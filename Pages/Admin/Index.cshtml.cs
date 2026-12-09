using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Constants;
using SkillSlot.Interfaces;
using SkillSlot.ViewModels;

namespace SkillSlot.Pages.Admin;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly IAdminReportService _adminReportService;

    public IndexModel(IAdminReportService adminReportService)
    {
        _adminReportService = adminReportService;
    }

    public AdminDashboardViewModel Stats { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Stats = await _adminReportService.GetDashboardAsync();
    }
}
