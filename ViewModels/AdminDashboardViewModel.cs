namespace SkillSlot.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalWorkshopsCount { get; set; }
    public int PublishedWorkshopsCount { get; set; }
    public int UpcomingSessionsCount { get; set; }
    public int CancelledSessionsCount { get; set; }
    public int ActiveTrainersCount { get; set; }
    public int ActiveBookingsCount { get; set; }
    public int TotalTrainersCount { get; set; }
    public int CompletedSessionsCount { get; set; }
    public int CancelledBookingsCount { get; set; }

    public int TotalUsersCount { get; set; }
    public int TotalUpcomingCapacity { get; set; }
    public int TotalUpcomingBooked { get; set; }
    public int AverageOccupancyPercent => TotalUpcomingCapacity > 0
        ? (int)Math.Round(TotalUpcomingBooked * 100.0 / TotalUpcomingCapacity)
        : 0;

    public IReadOnlyList<WorkshopPopularityItem> TopWorkshops { get; set; } = [];
    public IReadOnlyList<CategoryStatsItem> CategoryStats { get; set; } = [];
    public IReadOnlyList<SessionOccupancyItem> UpcomingOccupancy { get; set; } = [];
    public IReadOnlyList<AdminUserSummaryItem> Users { get; set; } = [];
    public IReadOnlyList<RecentBookingItem> RecentBookings { get; set; } = [];
}

public class WorkshopPopularityItem
{
    public int WorkshopId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int ActiveBookings { get; set; }
    public int TotalCapacity { get; set; }
}

public class CategoryStatsItem
{
    public string CategoryName { get; set; } = string.Empty;
    public int WorkshopsCount { get; set; }
    public int ActiveBookingsCount { get; set; }
}

public class SessionOccupancyItem
{
    public int SessionId { get; set; }
    public string WorkshopTitle { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public DateTime StartsAtUtc { get; set; }
    public int BookedSeats { get; set; }
    public int Capacity { get; set; }
    public int OccupancyPercent => Capacity > 0 ? (int)Math.Round(BookedSeats * 100.0 / Capacity) : 0;
}

public class AdminUserSummaryItem
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = [];
    public int ActiveBookingsCount { get; set; }
    public int CancelledBookingsCount { get; set; }
    public IReadOnlyList<string> ActiveWorkshopTitles { get; set; } = [];
}

public class RecentBookingItem
{
    public int BookingId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string WorkshopTitle { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public bool IsCancelled { get; set; }
}
