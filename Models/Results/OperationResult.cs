namespace SkillSlot.Models.Results;

public class OperationResult
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    public static OperationResult Success() => new() { IsSuccess = true };

    public static OperationResult Failure(string errorMessage) =>
        new() { IsSuccess = false, ErrorMessage = errorMessage };
}
