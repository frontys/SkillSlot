using System.ComponentModel.DataAnnotations;

namespace SkillSlot.Models;

public class WorkshopCategory
{
    public int Id { get; set; }

    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    public ICollection<Workshop> Workshops { get; set; } = new List<Workshop>();
}
