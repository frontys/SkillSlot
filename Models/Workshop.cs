namespace SkillSlot.Models;

public class Workshop
{
    public int Id { get; set; }
    public int WorkshopCategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public bool IsPublished { get; set; }
    public WorkshopCategory Category { get; set; } = null!;
    public ICollection<WorkshopSession> Sessions { get; set; } = new List<WorkshopSession>();
}
