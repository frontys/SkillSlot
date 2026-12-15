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

    public async Task<IReadOnlyList<Workshop>> SearchAsync(string? searchText, int? categoryId)
    {
        var query = _dbContext.Workshops
            .AsNoTracking()
            .Include(w => w.Category)
            .Where(w => w.IsPublished);

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(w => w.WorkshopCategoryId == categoryId.Value);
        }

        var workshops = await query
            .OrderBy(w => w.Title)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim();
            workshops = workshops
                .Where(w => w.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || w.Description.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return workshops;
    }

    public async Task<Workshop?> GetDetailsAsync(int workshopId)
    {
        return await _dbContext.Workshops
            .AsNoTracking()
            .Include(w => w.Category)
            .Include(w => w.Sessions.OrderBy(s => s.StartsAtUtc))
                .ThenInclude(s => s.Trainer)
            .Include(w => w.Sessions)
                .ThenInclude(s => s.Bookings.Where(b => b.Status == BookingStatus.Active))
            .FirstOrDefaultAsync(w => w.Id == workshopId && w.IsPublished);
    }

    public async Task<OperationResult> CreateAsync(WorkshopInputModel inputModel)
    {
        if (inputModel is null)
        {
            return OperationResult.Failure("Данные мастер-класса не переданы.");
        }

        var title = (inputModel.Title ?? string.Empty).Trim();
        var description = (inputModel.Description ?? string.Empty).Trim();

        if (title.Length < 5 || title.Length > 120)
        {
            return OperationResult.Failure("Название должно содержать от 5 до 120 символов.");
        }

        if (description.Length < 20 || description.Length > 1500)
        {
            return OperationResult.Failure("Описание должно содержать от 20 до 1500 символов.");
        }

        if (inputModel.DurationMinutes < 30 || inputModel.DurationMinutes > 240)
        {
            return OperationResult.Failure("Длительность должна быть от 30 до 240 минут.");
        }

        var categoryExists = await _dbContext.WorkshopCategories
            .AnyAsync(c => c.Id == inputModel.WorkshopCategoryId);

        if (!categoryExists)
        {
            return OperationResult.Failure("Выбранная категория не найдена.");
        }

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

        return OperationResult.Success();
    }
}
