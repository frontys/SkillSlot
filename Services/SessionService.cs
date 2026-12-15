using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Helpers;
using SkillSlot.InputModels;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;
using SkillSlot.Models.Results;

namespace SkillSlot.Services;

public class SessionService : ISessionService
{
    private readonly ApplicationDbContext _dbContext;

    public SessionService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<WorkshopSession>> GetUpcomingAsync(int? workshopId, int? trainerId)
    {
        var nowUtc = DateTime.UtcNow;

        var query = _dbContext.WorkshopSessions
            .AsNoTracking()
            .Include(s => s.Workshop)
                .ThenInclude(w => w.Category)
            .Include(s => s.Trainer)
            .Include(s => s.Bookings.Where(b => b.Status == BookingStatus.Active))
            .Where(s => s.Status == SessionStatus.Scheduled
                     && s.StartsAtUtc > nowUtc
                     && s.Workshop.IsPublished);

        if (workshopId.HasValue && workshopId.Value > 0)
        {
            query = query.Where(s => s.WorkshopId == workshopId.Value);
        }

        if (trainerId.HasValue && trainerId.Value > 0)
        {
            query = query.Where(s => s.TrainerId == trainerId.Value);
        }

        return await query
            .OrderBy(s => s.StartsAtUtc)
            .ToListAsync();
    }

    public async Task<WorkshopSession?> GetDetailsAsync(int sessionId)
    {
        return await _dbContext.WorkshopSessions
            .AsNoTracking()
            .Include(s => s.Workshop)
                .ThenInclude(w => w.Category)
            .Include(s => s.Trainer)
            .Include(s => s.Bookings.Where(b => b.Status == BookingStatus.Active))
            .FirstOrDefaultAsync(s => s.Id == sessionId);
    }

    public async Task<OperationResult> CreateAsync(SessionInputModel inputModel)
    {
        if (inputModel is null)
        {
            return OperationResult.Failure("Данные сеанса не переданы.");
        }

        if (inputModel.Capacity < 1 || inputModel.Capacity > 30)
        {
            return OperationResult.Failure("Вместимость должна быть от 1 до 30 мест.");
        }

        var roomName = (inputModel.RoomName ?? string.Empty).Trim();
        if (roomName.Length < 3 || roomName.Length > 80)
        {
            return OperationResult.Failure("Название аудитории должно содержать от 3 до 80 символов.");
        }

        var workshop = await _dbContext.Workshops
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == inputModel.WorkshopId);

        if (workshop is null)
        {
            return OperationResult.Failure("Мастер-класс не найден.");
        }

        var trainer = await _dbContext.Trainers
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == inputModel.TrainerId);

        if (trainer is null)
        {
            return OperationResult.Failure("Преподаватель не найден.");
        }

        if (!trainer.IsActive)
        {
            return OperationResult.Failure("Нельзя назначить неактивного преподавателя.");
        }

        var newStartUtc = TimeHelper.ToUtc(inputModel.StartsAtLocal);
        if (newStartUtc <= DateTime.UtcNow)
        {
            return OperationResult.Failure("Дата и время начала сеанса должны быть в будущем.");
        }

        var newEndUtc = newStartUtc.AddMinutes(workshop.DurationMinutes);

        var hasTrainerOverlap = await _dbContext.WorkshopSessions
            .AnyAsync(existing => existing.TrainerId == inputModel.TrainerId
                               && existing.Status == SessionStatus.Scheduled
                               && newStartUtc < existing.EndsAtUtc
                               && existing.StartsAtUtc < newEndUtc);

        if (hasTrainerOverlap)
        {
            return OperationResult.Failure("У выбранного преподавателя уже есть занятие в это время.");
        }

        var normalizedRoomName = roomName.ToLower();
        var hasRoomOverlap = await _dbContext.WorkshopSessions
            .AnyAsync(existing => existing.Status == SessionStatus.Scheduled
                               && existing.RoomName.ToLower() == normalizedRoomName
                               && newStartUtc < existing.EndsAtUtc
                               && existing.StartsAtUtc < newEndUtc);

        if (hasRoomOverlap)
        {
            return OperationResult.Failure($"Аудитория «{roomName}» уже занята в это время.");
        }

        var session = new WorkshopSession
        {
            WorkshopId = workshop.Id,
            TrainerId = trainer.Id,
            StartsAtUtc = newStartUtc,
            EndsAtUtc = newEndUtc,
            Capacity = inputModel.Capacity,
            RoomName = roomName,
            Status = SessionStatus.Scheduled
        };

        _dbContext.WorkshopSessions.Add(session);
        await _dbContext.SaveChangesAsync();

        return OperationResult.Success();
    }

    public async Task<OperationResult> CancelSessionAsync(int sessionId)
    {
        var session = await _dbContext.WorkshopSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null)
        {
            return OperationResult.Failure("Сеанс не найден.");
        }

        if (session.Status == SessionStatus.Cancelled)
        {
            return OperationResult.Failure("Сеанс уже отменён.");
        }

        if (session.Status == SessionStatus.Completed || session.EndsAtUtc <= DateTime.UtcNow)
        {
            return OperationResult.Failure("Нельзя отменить уже завершившийся сеанс.");
        }

        session.Status = SessionStatus.Cancelled;
        await _dbContext.SaveChangesAsync();

        return OperationResult.Success();
    }
}
