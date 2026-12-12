namespace SkillSlot.Models;

public class Trainer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<WorkshopSession> Sessions { get; set; } = new List<WorkshopSession>();
}
