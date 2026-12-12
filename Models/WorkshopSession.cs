namespace SkillSlot.Models;

public class WorkshopSession
{
    public int Id { get; set; }
    public int WorkshopId { get; set; }
    public int TrainerId { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public int Capacity { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;
    public Workshop Workshop { get; set; } = null!;
    public Trainer Trainer { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
