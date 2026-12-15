using System.Data;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Enums;
using SkillSlot.Models.Results;

namespace SkillSlot.Services;

public class BookingService : IBookingService
{
    private static readonly TimeSpan MinimumCancellationNotice = TimeSpan.FromHours(2);
    private readonly ApplicationDbContext _dbContext;

    public BookingService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BookingResult> ReserveAsync(string userId, int sessionId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return BookingResult.Failure("Пользователь не авторизован.");
        }

        var userExists = await _dbContext.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
        {
            return BookingResult.Failure("Учётная запись не найдена. Выйдите и войдите в аккаунт повторно.");
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            var session = await _dbContext.WorkshopSessions
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session is null)
            {
                return BookingResult.Failure("Сеанс не найден.");
            }

            if (session.Status == SessionStatus.Cancelled)
            {
                return BookingResult.Failure("Сеанс отменён.");
            }

            if (session.Status != SessionStatus.Scheduled)
            {
                return BookingResult.Failure("Сеанс уже завершён.");
            }

            var nowUtc = DateTime.UtcNow;
            if (session.StartsAtUtc <= nowUtc)
            {
                return BookingResult.Failure("Сеанс уже начался или завершился.");
            }

            var hasActiveBooking = await _dbContext.Bookings.AnyAsync(b =>
                b.UserId == userId &&
                b.WorkshopSessionId == sessionId &&
                b.Status == BookingStatus.Active);

            if (hasActiveBooking)
            {
                return BookingResult.Failure("Вы уже записаны на этот сеанс.");
            }

            var activeBookingsCount = await _dbContext.Bookings.CountAsync(b =>
                b.WorkshopSessionId == sessionId &&
                b.Status == BookingStatus.Active);

            if (activeBookingsCount >= session.Capacity)
            {
                return BookingResult.Failure("Свободных мест на сеанс не осталось.");
            }

            var booking = new Booking
            {
                UserId = userId,
                WorkshopSessionId = sessionId,
                Status = BookingStatus.Active,
                CreatedAtUtc = nowUtc
            };

            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return BookingResult.Success(booking.Id);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            return BookingResult.Failure("Не удалось завершить запись из-за параллельного изменения данных. Попробуйте ещё раз.");
        }
    }

    public async Task<OperationResult> CancelAsync(string userId, int bookingId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return OperationResult.Failure("Пользователь не авторизован.");
        }

        var booking = await _dbContext.Bookings
            .Include(b => b.WorkshopSession)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

        if (booking is null)
        {
            return OperationResult.Failure("Запись не найдена.");
        }

        if (booking.Status != BookingStatus.Active)
        {
            return OperationResult.Failure("Запись уже отменена.");
        }

        var nowUtc = DateTime.UtcNow;
        if (booking.WorkshopSession.StartsAtUtc - nowUtc < MinimumCancellationNotice)
        {
            return OperationResult.Failure("Поздно отменять запись");
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync();

        return OperationResult.Success();
    }

    public async Task<IReadOnlyList<Booking>> GetMyBookingsAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Array.Empty<Booking>();
        }

        return await _dbContext.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .Include(b => b.WorkshopSession)
                .ThenInclude(s => s.Workshop)
            .Include(b => b.WorkshopSession)
                .ThenInclude(s => s.Trainer)
            .OrderByDescending(b => b.WorkshopSession.StartsAtUtc)
            .ToListAsync();
    }

    public async Task<int> GetAvailableSeatsAsync(int sessionId)
    {
        var session = await _dbContext.WorkshopSessions
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null || session.Status != SessionStatus.Scheduled)
        {
            return 0;
        }

        var bookedSeats = await _dbContext.Bookings.CountAsync(b =>
            b.WorkshopSessionId == sessionId &&
            b.Status == BookingStatus.Active);

        return Math.Max(0, session.Capacity - bookedSeats);
    }
}
