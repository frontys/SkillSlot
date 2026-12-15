using System.ComponentModel.DataAnnotations;
using SkillSlot.Models.Enums;

namespace SkillSlot.Models;

public class WorkshopSession
{
    public int Id { get; set; }

    [Required]
    public int WorkshopId { get; set; }

    [Required]
    public int TrainerId { get; set; }

    public DateTime StartsAtUtc { get; set; }

    public DateTime EndsAtUtc { get; set; }

    [Range(1, 30)]
    public int Capacity { get; set; }

    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string RoomName { get; set; } = string.Empty;

    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

    public Workshop Workshop { get; set; } = null!;

    public Trainer Trainer { get; set; } = null!;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
