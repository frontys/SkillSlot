using SkillSlot.Models;
using SkillSlot.Models.Results;

namespace SkillSlot.Interfaces;

public interface IBookingService
{
    Task<BookingResult> ReserveAsync(string userId, int sessionId);
    Task<OperationResult> CancelAsync(string userId, int bookingId);
    Task<IReadOnlyList<Booking>> GetMyBookingsAsync(string userId);
    Task<int> GetAvailableSeatsAsync(int sessionId);
}
