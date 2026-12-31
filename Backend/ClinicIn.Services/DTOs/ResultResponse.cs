namespace ClinicIn.Services.DTOs;

public record ResultResponse
{
    public bool IsSucceed { get; set; }
    public string Message { get; set; } = string.Empty;
}

public record ResultResponse<T> : ResultResponse
{
    public T? Data { get; set; }
}

public static class ResultFactory
{
    public static ResultResponse<T> Success<T>(T data, string message = "") => new() { IsSucceed = true, Data = data, Message = message };
    public static ResultResponse Success(string message = "") => new() { IsSucceed = true, Message = message };
    public static ResultResponse<T> Error<T>(string message) => new() { IsSucceed = false, Message = message };
    public static ResultResponse Error(string message) => new() { IsSucceed = false, Message = message };
}
