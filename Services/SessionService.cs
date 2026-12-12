using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.InputModels;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;
using SkillSlot.Models.Results;

public class SessionService : ISessionService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<SessionService> _logger;
    private readonly string _timeZoneId;

    public SessionService(
        ApplicationDbContext dbContext,
        IConfiguration configuration,
        ILogger<SessionService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
        _timeZoneId = configuration["AppSettings:TimeZoneId"] ?? "UTC";
    }

    //Вывести ближайшие сеансы по фильтрам.

    public async Task<IReadOnlyList<WorkshopSession>> GetUpcomingAsync(int? workshopId, int? trainerId)
    {
        var nowUtc = DateTime.UtcNow;

        var query = _dbContext.WorkshopSessions
            .AsNoTracking()
            .Include(s => s.Workshop)
            .Include(s => s.Trainer)
            .Include(s => s.Bookings.Where(b => b.Status == BookingStatus.Active))
            .Where(s => s.Status == SessionStatus.Scheduled && s.StartsAtUtc > nowUtc);

        if (workshopId.HasValue)
        {
            query = query.Where(s => s.WorkshopId == workshopId.Value);
        }

        if (trainerId.HasValue)
        {
            query = query.Where(s => s.TrainerId == trainerId.Value);
        }

        return await query
            .OrderBy(s => s.StartsAtUtc)
            .ToListAsync();
    }


    // Карточка конкретного сеанса 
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

    // Создать занятие
    public async Task<OperationResult> CreateAsync(SessionInputModel inputModel)
    {
        if (inputModel == null)
        {
            return Fail("Данные сеанса не переданы.");
        }

        if (inputModel.Capacity is < 1 or > 30)
        {
            return Fail("Вместимость должна быть от 1 до 30 мест.");
        }

        var roomName = inputModel.RoomName?.Trim() ?? string.Empty;
        if (roomName.Length is < 3 or > 80)
        {
            return Fail("Название аудитории должно содержать от 3 до 80 символов.");
        }

        var workshop = await _dbContext.Workshops
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == inputModel.WorkshopId);

        if (workshop == null)
        {
            return Fail("Мастер-класс не найден.");
        }

        var trainer = await _dbContext.Trainers
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == inputModel.TrainerId);

        if (trainer == null)
        {
            return Fail("Преподаватель не найден.");
        }

        if (!trainer.IsActive)
        {
            return Fail("Нельзя создать сеанс с неактивным преподавателем.");
        }

        DateTime newStartUtc;
        try
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(_timeZoneId);
            var unspecified = DateTime.SpecifyKind(inputModel.StartsAtLocal, DateTimeKind.Unspecified);
            newStartUtc = TimeZoneInfo.ConvertTimeToUtc(unspecified, timeZone);
        }
        catch (TimeZoneNotFoundException ex)
        {
            _logger.LogError(ex, "Часовой пояс {TimeZoneId} не найден", _timeZoneId);
            return Fail("Ошибка настройки часового пояса. Обратитесь к администратору.");
        }
        catch (ArgumentException)
        {
            return Fail("Некорректная дата или время начала.");
        }

        if (newStartUtc <= DateTime.UtcNow)
        {
            return Fail("Время начала сеанса должно быть в будущем.");
        }

        DateTime newEndUtc = newStartUtc.AddMinutes(workshop.DurationMinutes);


        bool hasTrainerOverlap = await _dbContext.WorkshopSessions.AnyAsync(existing =>
            existing.TrainerId == inputModel.TrainerId &&
            existing.Status == SessionStatus.Scheduled &&
            newStartUtc < existing.EndsAtUtc &&
            existing.StartsAtUtc < newEndUtc);

        if (hasTrainerOverlap)
        {
            return Fail("У преподавателя уже есть пересекающееся занятие в это время.");
        }

        var normalizedRoomName = roomName.ToLower();

        bool hasRoomOverlap = await _dbContext.WorkshopSessions.AnyAsync(existing =>
            existing.Status == SessionStatus.Scheduled &&
            existing.RoomName.ToLower() == normalizedRoomName &&
            newStartUtc < existing.EndsAtUtc &&
            existing.StartsAtUtc < newEndUtc);

        if (hasRoomOverlap)
        {
            return Fail($"Аудитория «{roomName}» уже занята в это время.");
        }
        var session = new WorkshopSession
        {
            WorkshopId = inputModel.WorkshopId,
            TrainerId = inputModel.TrainerId,
            StartsAtUtc = newStartUtc,
            EndsAtUtc = newEndUtc,
            Capacity = inputModel.Capacity,
            RoomName = roomName,
            Status = SessionStatus.Scheduled
        };

        _dbContext.WorkshopSessions.Add(session);
        await _dbContext.SaveChangesAsync();

        return new OperationResult { IsSuccess = true };
    }

    // Отменить сеанс организатором
    public async Task<OperationResult> CancelSessionAsync(int sessionId)
    {
        var session = await _dbContext.WorkshopSessions
        .Include(s => s.Bookings.Where(b => b.Status == BookingStatus.Active))
        .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
        {
            return Fail("Сеанс не найден.");
        }

        if (session.Status == SessionStatus.Cancelled)
        {
            return Fail("Сеанс уже отменён.");
        }

        if (session.Status == SessionStatus.Completed || session.EndsAtUtc <= DateTime.UtcNow)
        {
            return Fail("Нельзя отменить уже завершённый сеанс.");
        }

        session.Status = SessionStatus.Cancelled;
        foreach (var booking in session.Bookings)
        {
            booking.Status = BookingStatus.Cancelled;
        }
        await _dbContext.SaveChangesAsync();

        return new OperationResult { IsSuccess = true };
    }
    private static OperationResult Fail(string message) => new() { IsSuccess = false, ErrorMessage = message };
}