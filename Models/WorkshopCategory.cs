namespace SkillSlot.Models;

public class WorkshopCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<Workshop> Workshops { get; set; } = new List<Workshop>();
}
