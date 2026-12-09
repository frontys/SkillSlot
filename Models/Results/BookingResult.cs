namespace SkillSlot.Models.Results;

public class BookingResult : OperationResult
{
    public int? BookingId { get; set; }

    public static BookingResult Success(int bookingId) =>
        new() { IsSuccess = true, BookingId = bookingId };

    public new static BookingResult Failure(string errorMessage) =>
        new() { IsSuccess = false, ErrorMessage = errorMessage };
}
