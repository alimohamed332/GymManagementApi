namespace GymManagementApi.DTOs.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; } = true;
    public string? Message { get; set; }
    public T? Data { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> MessageOnly(string message) =>
        new() { Success = true, Message = message, Data = default };

    public static ApiResponse<T> Error(string? message = null, Dictionary<string, string[]>? errors = null) =>
        new() { Success = false, Message = message , Errors = errors};
}

public class ApiErrorResponse
{
    public bool Success { get; set; } = false;
    public string Message { get; set; } = default!;
    public Dictionary<string, string[]>? Errors { get; set; }
}
