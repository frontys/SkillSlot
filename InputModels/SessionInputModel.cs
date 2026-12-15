using System.ComponentModel.DataAnnotations;

namespace SkillSlot.InputModels;

public class SessionInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите мастер-класс.")]
    public int WorkshopId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите преподавателя.")]
    public int TrainerId { get; set; }

    [Required(ErrorMessage = "Укажите дату и время начала.")]
    public DateTime StartsAtLocal { get; set; }

    [Range(1, 30, ErrorMessage = "Вместимость должна быть от 1 до 30 мест.")]
    public int Capacity { get; set; } = 15;

    [Required(ErrorMessage = "Укажите аудиторию.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Название аудитории должно быть от 3 до 80 символов.")]
    public string RoomName { get; set; } = string.Empty;
}
