using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;
using SkillSlot.Models.Results;

namespace SkillSlot.Services;
public class BookingService(ApplicationDbContext db) : IBookingService
{
    public async Task<BookingResult> ReserveAsync(string userId, int sessionId)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var session = await db.WorkshopSessions.FirstOrDefaultAsync(x => x.Id == sessionId);
        if (session is null) return new BookingResult { ErrorMessage = "Сеанс не найден." };
        if (session.Status != SessionStatus.Scheduled || session.StartsAtUtc <= DateTime.UtcNow)
            return new BookingResult { ErrorMessage = "Запись на этот сеанс недоступна." };
        if (await db.Bookings.AnyAsync(x => x.UserId == userId && x.WorkshopSessionId == sessionId && x.Status == BookingStatus.Active))
            return new BookingResult { ErrorMessage = "Вы уже записаны на этот сеанс." };
        var count = await db.Bookings.CountAsync(x => x.WorkshopSessionId == sessionId && x.Status == BookingStatus.Active);
        if (count >= session.Capacity) return new BookingResult { ErrorMessage = "Свободных мест нет." };

        var old = await db.Bookings.FirstOrDefaultAsync(x => x.UserId == userId && x.WorkshopSessionId == sessionId && x.Status == BookingStatus.Cancelled);
        if (old is not null)
        {
            old.Status = BookingStatus.Active;
            old.CancelledAtUtc = null;
            old.CreatedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return new BookingResult { IsSuccess = true, BookingId = old.Id };
        }

        var booking = new Booking { UserId = userId, WorkshopSessionId = sessionId };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return new BookingResult { IsSuccess = true, BookingId = booking.Id };
    }

    public async Task<OperationResult> CancelAsync(string userId, int bookingId)
    {
        var booking = await db.Bookings.Include(x => x.WorkshopSession)
            .FirstOrDefaultAsync(x => x.Id == bookingId && x.UserId == userId);
        if (booking is null) return OperationResult.Fail("Запись не найдена.");
        if (booking.Status != BookingStatus.Active) return OperationResult.Fail("Запись уже отменена.");
        if (booking.WorkshopSession.StartsAtUtc - DateTime.UtcNow < TimeSpan.FromHours(2))
            return OperationResult.Fail("Поздно отменять запись: до начала меньше двух часов.");
        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<IReadOnlyList<Booking>> GetMyBookingsAsync(string userId) =>
        await db.Bookings.AsNoTracking().Include(x => x.WorkshopSession)
            .ThenInclude(x => x.Workshop).Include(x => x.WorkshopSession.Trainer)
            .Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync();

    public async Task<int> GetAvailableSeatsAsync(int sessionId)
    {
        var session = await db.WorkshopSessions.FindAsync(sessionId);
        if (session is null || session.Status != SessionStatus.Scheduled || session.StartsAtUtc <= DateTime.UtcNow) return 0;
        var booked = await db.Bookings.CountAsync(x => x.WorkshopSessionId == sessionId && x.Status == BookingStatus.Active);
        return Math.Max(0, session.Capacity - booked);
    }
}
