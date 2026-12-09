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
}
