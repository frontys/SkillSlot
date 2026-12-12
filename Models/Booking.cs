namespace SkillSlot.Models;

public class Booking
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int WorkshopSessionId { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Active;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAtUtc { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public WorkshopSession WorkshopSession { get; set; } = null!;
}
