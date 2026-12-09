using System.ComponentModel.DataAnnotations;

namespace SkillSlot.InputModels;

public class WorkshopInputModel
{
    [Required]
    [StringLength(120, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1500, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [Range(30, 240)]
    public int DurationMinutes { get; set; } = 90;

    [Range(1, int.MaxValue)]
    public int WorkshopCategoryId { get; set; }

    public bool IsPublished { get; set; }
}
