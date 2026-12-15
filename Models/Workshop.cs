using System.ComponentModel.DataAnnotations;

namespace SkillSlot.Models;

public class Workshop
{
    public int Id { get; set; }

    [Required]
    public int WorkshopCategoryId { get; set; }

    [Required]
    [StringLength(120, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1500, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [Range(30, 240)]
    public int DurationMinutes { get; set; }

    public bool IsPublished { get; set; }

    public WorkshopCategory Category { get; set; } = null!;

    public ICollection<WorkshopSession> Sessions { get; set; } = new List<WorkshopSession>();
}
