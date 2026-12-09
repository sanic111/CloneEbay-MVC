namespace Services;

/// <summary>Result of a business operation: success flag, message for the UI and an optional machine readable code.</summary>
public class ServiceResult
{
    public bool Success { get; private set; }
    public string Message { get; private set; } = "";
    public string? ErrorCode { get; private set; }

    public static ServiceResult Ok(string message = "") => new() { Success = true, Message = message };
    public static ServiceResult Fail(string message, string? errorCode = null) =>
        new() { Success = false, Message = message, ErrorCode = errorCode };
}

public class ServiceResult<T>
{
    public bool Success { get; private set; }
    public string Message { get; private set; } = "";
    public string? ErrorCode { get; private set; }
    public T? Data { get; private set; }

    public static ServiceResult<T> Ok(T data, string message = "") =>
        new() { Success = true, Data = data, Message = message };
    public static ServiceResult<T> Fail(string message, string? errorCode = null) =>
        new() { Success = false, Message = message, ErrorCode = errorCode };
}
