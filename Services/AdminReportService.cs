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

        var totalWorkshops = await _dbContext.Workshops.CountAsync();
        var publishedWorkshops = await _dbContext.Workshops.CountAsync(w => w.IsPublished);
        var upcomingSessionsCount = await _dbContext.WorkshopSessions.CountAsync(
            s => s.Status == SessionStatus.Scheduled && s.EndsAtUtc > nowUtc);
        var cancelledSessionsCount = await _dbContext.WorkshopSessions.CountAsync(
            s => s.Status == SessionStatus.Cancelled);
        var activeTrainersCount = await _dbContext.Trainers.CountAsync(t => t.IsActive);
        var activeBookingsCount = await _dbContext.Bookings.CountAsync(
            b => b.Status == BookingStatus.Active);
        var totalTrainersCount = await _dbContext.Trainers.CountAsync();
        var completedSessionsCount = await _dbContext.WorkshopSessions.CountAsync(
            s => s.Status == SessionStatus.Completed
                || (s.Status == SessionStatus.Scheduled && s.EndsAtUtc <= nowUtc));
        var cancelledBookingsCount = await _dbContext.Bookings.CountAsync(
            b => b.Status == BookingStatus.Cancelled);
        var totalUsersCount = await _dbContext.Users.CountAsync();

        var upcomingSessions = await _dbContext.WorkshopSessions
            .AsNoTracking()
            .Include(s => s.Workshop)
                .ThenInclude(w => w.Category)
            .Include(s => s.Trainer)
            .Include(s => s.Bookings)
            .Where(s => s.Status == SessionStatus.Scheduled && s.EndsAtUtc > nowUtc)
            .OrderBy(s => s.StartsAtUtc)
            .ToListAsync();

        var totalUpcomingCapacity = upcomingSessions.Sum(s => s.Capacity);
        var totalUpcomingBooked = upcomingSessions.Sum(s => s.Bookings.Count(b => b.Status == BookingStatus.Active));

        var upcomingOccupancy = upcomingSessions
            .Take(8)
            .Select(s => new SessionOccupancyItem
            {
                SessionId = s.Id,
                WorkshopTitle = s.Workshop.Title,
                TrainerName = s.Trainer.FullName,
                RoomName = s.RoomName,
                StartsAtUtc = s.StartsAtUtc,
                BookedSeats = s.Bookings.Count(b => b.Status == BookingStatus.Active),
                Capacity = s.Capacity
            })
            .ToList();

        var workshopsData = await _dbContext.Workshops
            .AsNoTracking()
            .Include(w => w.Category)
            .Include(w => w.Sessions)
                .ThenInclude(s => s.Bookings)
            .Where(w => w.IsPublished)
            .ToListAsync();

        var topWorkshops = workshopsData
            .Select(w => new WorkshopPopularityItem
            {
                WorkshopId = w.Id,
                Title = w.Title,
                CategoryName = w.Category.Name,
                ActiveBookings = w.Sessions.Sum(s => s.Bookings.Count(b => b.Status == BookingStatus.Active)),
                TotalCapacity = w.Sessions.Where(s => s.Status == SessionStatus.Scheduled).Sum(s => s.Capacity)
            })
            .OrderByDescending(w => w.ActiveBookings)
            .ThenBy(w => w.Title)
            .Take(8)
            .ToList();

        var categoryStats = workshopsData
            .GroupBy(w => w.Category.Name)
            .Select(g => new CategoryStatsItem
            {
                CategoryName = g.Key,
                WorkshopsCount = g.Count(),
                ActiveBookingsCount = g.Sum(w => w.Sessions.Sum(s => s.Bookings.Count(b => b.Status == BookingStatus.Active)))
            })
            .OrderByDescending(c => c.ActiveBookingsCount)
            .ThenByDescending(c => c.WorkshopsCount)
            .ToList();

        var usersRaw = await _dbContext.Users
            .AsNoTracking()
            .Include(u => u.Bookings)
                .ThenInclude(b => b.WorkshopSession)
                    .ThenInclude(s => s.Workshop)
            .OrderByDescending(u => u.CreatedAtUtc)
            .ToListAsync();

        var userRolesLookup = await (
            from ur in _dbContext.UserRoles.AsNoTracking()
            join r in _dbContext.Roles.AsNoTracking() on ur.RoleId equals r.Id
            select new { ur.UserId, RoleName = r.Name ?? string.Empty }
        ).ToListAsync();

        var rolesByUser = userRolesLookup
            .GroupBy(x => x.UserId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)g.Select(x => x.RoleName).ToList());

        var users = usersRaw
            .Select(u => new AdminUserSummaryItem
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                CreatedAtUtc = u.CreatedAtUtc,
                Roles = rolesByUser.TryGetValue(u.Id, out var r) ? r : [],
                ActiveBookingsCount = u.Bookings.Count(b => b.Status == BookingStatus.Active),
                CancelledBookingsCount = u.Bookings.Count(b => b.Status == BookingStatus.Cancelled),
                ActiveWorkshopTitles = u.Bookings
                    .Where(b => b.Status == BookingStatus.Active)
                    .Select(b => b.WorkshopSession.Workshop.Title)
                    .Distinct()
                    .ToList()
            })
            .ToList();

        var recentBookings = await _dbContext.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.WorkshopSession)
                .ThenInclude(s => s.Workshop)
            .OrderByDescending(b => b.CreatedAtUtc)
            .Take(8)
            .Select(b => new RecentBookingItem
            {
                BookingId = b.Id,
                UserFullName = b.User.FullName,
                UserEmail = b.User.Email ?? string.Empty,
                WorkshopTitle = b.WorkshopSession.Workshop.Title,
                CreatedAtUtc = b.CreatedAtUtc,
                IsCancelled = b.Status == BookingStatus.Cancelled
            })
            .ToListAsync();

        return new AdminDashboardViewModel
        {
            TotalWorkshopsCount = totalWorkshops,
            PublishedWorkshopsCount = publishedWorkshops,
            UpcomingSessionsCount = upcomingSessionsCount,
            CancelledSessionsCount = cancelledSessionsCount,
            ActiveTrainersCount = activeTrainersCount,
            ActiveBookingsCount = activeBookingsCount,
            TotalTrainersCount = totalTrainersCount,
            CompletedSessionsCount = completedSessionsCount,
            CancelledBookingsCount = cancelledBookingsCount,
            TotalUsersCount = totalUsersCount,
            TotalUpcomingCapacity = totalUpcomingCapacity,
            TotalUpcomingBooked = totalUpcomingBooked,
            TopWorkshops = topWorkshops,
            CategoryStats = categoryStats,
            UpcomingOccupancy = upcomingOccupancy,
            Users = users,
            RecentBookings = recentBookings
        };
    }
}
