using System.ComponentModel.DataAnnotations;

namespace SkillSlot.Models;

public class Trainer
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(120, MinimumLength = 5)]
    public string Specialization { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<WorkshopSession> Sessions { get; set; } = new List<WorkshopSession>();
}
