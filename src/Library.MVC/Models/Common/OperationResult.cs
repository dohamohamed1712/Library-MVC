namespace Library.MVC.Models.Common;

/// <summary>Lightweight result type for service operations.</summary>
public record OperationResult(bool Success, string? Message = null)
{
    public static OperationResult Ok(string? message = null) => new(true, message);

    public static OperationResult Fail(string message) => new(false, message);
}
