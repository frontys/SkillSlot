using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.InputModels;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;
using SkillSlot.Models.Results;

namespace SkillSlot.Services;

public class WorkshopService : IWorkshopService
{
    private readonly ApplicationDbContext _dbContext;

    public WorkshopService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Показать опубликованные мастер-классы с фильтрацией
    public async Task<IReadOnlyList<Workshop>> SearchAsync(string? searchText, int? categoryId)
    {
        var query = _dbContext.Workshops
            .AsNoTracking()
            .Include(w => w.Category)
            .Where(w => w.IsPublished);

        if (categoryId.HasValue)
            query = query.Where(w => w.WorkshopCategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var text = searchText.Trim().ToLower();
            query = query.Where(w => w.Title.ToLower().Contains(text));
        }

        return await query.OrderBy(w => w.Title).ToListAsync();
    }

    // Получить описание и занятия по теме.

    public async Task<Workshop?> GetDetailsAsync(int workshopId)
    {
        return await _dbContext.Workshops
             .AsNoTracking()
             .Include(w => w.Category)
             .Include(w => w.Sessions)
             .ThenInclude(s => s.Trainer)
             .FirstOrDefaultAsync(w => w.Id == workshopId && w.IsPublished);


    }

    // : Администратор добавляет мастер-класс
    public async Task<OperationResult> CreateAsync(WorkshopInputModel inputModel)
    {
        if (inputModel == null)
            return new OperationResult { IsSuccess = false, ErrorMessage = "Данные мастер-класса не переданы." };

        var title = inputModel.Title?.Trim() ?? string.Empty;
        if (title.Length < 5 || title.Length > 120)
            return new OperationResult { IsSuccess = false, ErrorMessage = "Название должно содержать от 5 до 120 символов." };
        bool titleExists = await _dbContext.Workshops.AnyAsync(w => w.Title == title);

        if (titleExists)
            return new OperationResult { IsSuccess = false, ErrorMessage = "Мастер-класс с таким названием уже существует." };
            
        var description = inputModel.Description?.Trim() ?? string.Empty;
        if (description.Length < 20 || description.Length > 1500)
            return new OperationResult { IsSuccess = false, ErrorMessage = "Описание должно содержать от 20 до 1500 символов." };

        if (inputModel.DurationMinutes < 30 || inputModel.DurationMinutes > 240)
            return new OperationResult { IsSuccess = false, ErrorMessage = "Длительность должна быть от 30 до 240 минут." };

        bool categoryExists = await _dbContext.WorkshopCategories
            .AnyAsync(c => c.Id == inputModel.WorkshopCategoryId);

        if (!categoryExists)
            return new OperationResult { IsSuccess = false, ErrorMessage = "Категория не найдена." };

        var workshop = new Workshop
        {
            WorkshopCategoryId = inputModel.WorkshopCategoryId,
            Title = title,
            Description = description,
            DurationMinutes = inputModel.DurationMinutes,
            IsPublished = inputModel.IsPublished
        };

        _dbContext.Workshops.Add(workshop);
        await _dbContext.SaveChangesAsync();

        return new OperationResult { IsSuccess = true };
    }
}