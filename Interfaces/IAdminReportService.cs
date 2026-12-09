using SkillSlot.ViewModels;

namespace SkillSlot.Interfaces;

public interface IAdminReportService
{
    Task<AdminDashboardViewModel> GetDashboardAsync();
}
