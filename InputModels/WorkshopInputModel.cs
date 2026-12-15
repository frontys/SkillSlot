using System.ComponentModel.DataAnnotations;

namespace SkillSlot.InputModels;

public class WorkshopInputModel
{
    [Required(ErrorMessage = "Введите название мастер-класса.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "Название должно содержать от 5 до 120 символов.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите описание мастер-класса.")]
    [StringLength(1500, MinimumLength = 20, ErrorMessage = "Описание должно содержать от 20 до 1500 символов.")]
    public string Description { get; set; } = string.Empty;

    [Range(30, 240, ErrorMessage = "Длительность должна быть от 30 до 240 минут.")]
    public int DurationMinutes { get; set; } = 90;

    [Range(1, int.MaxValue, ErrorMessage = "Выберите направление.")]
    public int WorkshopCategoryId { get; set; }

    public bool IsPublished { get; set; }
}
