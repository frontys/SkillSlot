using System.ComponentModel.DataAnnotations;
using SkillSlot.Models.Enums;

namespace SkillSlot.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int WorkshopSessionId { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Active;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? CancelledAtUtc { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public WorkshopSession WorkshopSession { get; set; } = null!;
}
