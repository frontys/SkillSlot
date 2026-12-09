using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models.Enums;
using SkillSlot.ViewModels;

namespace SkillSlot.Services;

public class AdminReportService : IAdminReportService
{
    private readonly ApplicationDbContext _dbContext;

    public AdminReportService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AdminDashboardViewModel> GetDashboardAsync()
    {
        var nowUtc = DateTime.UtcNow;

        return new AdminDashboardViewModel
        {
            TotalWorkshopsCount = await _dbContext.Workshops.CountAsync(),
            PublishedWorkshopsCount = await _dbContext.Workshops.CountAsync(w => w.IsPublished),
            UpcomingSessionsCount = await _dbContext.WorkshopSessions.CountAsync(
                s => s.Status == SessionStatus.Scheduled && s.EndsAtUtc > nowUtc),
            CancelledSessionsCount = await _dbContext.WorkshopSessions.CountAsync(
                s => s.Status == SessionStatus.Cancelled),
            ActiveTrainersCount = await _dbContext.Trainers.CountAsync(t => t.IsActive),
            ActiveBookingsCount = await _dbContext.Bookings.CountAsync(
                b => b.Status == BookingStatus.Active),
            TotalTrainersCount = await _dbContext.Trainers.CountAsync(),
            CompletedSessionsCount = await _dbContext.WorkshopSessions.CountAsync(
                s => s.Status == SessionStatus.Completed
                    || (s.Status == SessionStatus.Scheduled && s.EndsAtUtc <= nowUtc)),
            CancelledBookingsCount = await _dbContext.Bookings.CountAsync(
                b => b.Status == BookingStatus.Cancelled)
        };
    }
}
