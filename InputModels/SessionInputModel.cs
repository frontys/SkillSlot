using System.ComponentModel.DataAnnotations;

namespace SkillSlot.InputModels;

public class SessionInputModel
{
    [Range(1, int.MaxValue)]
    public int WorkshopId { get; set; }

    [Range(1, int.MaxValue)]
    public int TrainerId { get; set; }

    [Required]
    public DateTime StartsAtLocal { get; set; }

    [Range(1, 30)]
    public int Capacity { get; set; } = 15;

    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string RoomName { get; set; } = string.Empty;
}
