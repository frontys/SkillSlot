using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Constants;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.ViewModels;

namespace SkillSlot.Pages.Admin;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly IAdminReportService _adminReportService;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(IAdminReportService adminReportService, UserManager<ApplicationUser> userManager)
    {
        _adminReportService = adminReportService;
        _userManager = userManager;
    }

    public AdminDashboardViewModel Stats { get; private set; } = new();
    public string CurrentUserId { get; private set; } = string.Empty;

    public async Task OnGetAsync()
    {
        CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        Stats = await _adminReportService.GetDashboardAsync();
    }

    public async Task<IActionResult> OnPostToggleAdminAsync(string userId)
    {
        var currentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId) || userId == currentId)
        {
            TempData["ErrorMessage"] = "Нельзя изменить роль Admin у самого себя.";
            return RedirectToPage();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            TempData["ErrorMessage"] = "Пользователь не найден.";
            return RedirectToPage();
        }

        if (await _userManager.IsInRoleAsync(user, RoleNames.Admin))
        {
            await _userManager.RemoveFromRoleAsync(user, RoleNames.Admin);
            await _userManager.UpdateSecurityStampAsync(user);
            TempData["SuccessMessage"] = $"Роль Admin снята с пользователя {user.FullName}.";
        }
        else
        {
            await _userManager.AddToRoleAsync(user, RoleNames.Admin);
            await _userManager.UpdateSecurityStampAsync(user);
            TempData["SuccessMessage"] = $"Пользователю {user.FullName} выдана роль Admin.";
        }

        return RedirectToPage();
    }
}
