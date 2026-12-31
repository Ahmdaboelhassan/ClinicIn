using System.Runtime.CompilerServices;
using ClinicIn.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace ClinicIn.Services.DTOs;

// An empty title is replaced by the frontend with the name of the type.
public record MessageDto(EMessageType Type, string Body, string Title = "");

public record ResultResponse
{
    public bool IsSucceed { get; set; }
    // Also sent as the HTTP status.
    public int StatusCode { get; set; }
    // Null when there is nothing to show.
    public MessageDto? Message { get; set; }
}

public record ResultResponse<T> : ResultResponse
{
    public T? Data { get; set; }
}

public static class ResultFactory
{
    public static ResultResponse<T> Success<T>(T data, string message = "", string title = "", int statusCode = StatusCodes.Status200OK)
        => Create(data, true, EMessageType.Success, message, title, statusCode);

    [OverloadResolutionPriority(1)]
    public static ResultResponse Success(string message = "", string title = "", int statusCode = StatusCodes.Status200OK)
        => Create(true, EMessageType.Success, message, title, statusCode);

    public static ResultResponse<T> Warn<T>(T data, string message, string title = "", int statusCode = StatusCodes.Status200OK)
        => Create(data, true, EMessageType.Warn, message, title, statusCode);

    [OverloadResolutionPriority(1)]
    public static ResultResponse Warn(string message, string title = "", int statusCode = StatusCodes.Status200OK)
        => Create(true, EMessageType.Warn, message, title, statusCode);

    public static ResultResponse<T> Info<T>(T data, string message, string title = "", int statusCode = StatusCodes.Status200OK)
        => Create(data, true, EMessageType.Info, message, title, statusCode);

    [OverloadResolutionPriority(1)]
    public static ResultResponse Info(string message, string title = "", int statusCode = StatusCodes.Status200OK)
        => Create(true, EMessageType.Info, message, title, statusCode);

    public static ResultResponse<T> Error<T>(string message, string title = "", int statusCode = StatusCodes.Status400BadRequest)
        => Create<T>(default, false, EMessageType.Error, message, title, statusCode);

    public static ResultResponse Error(string message, string title = "", int statusCode = StatusCodes.Status400BadRequest)
        => Create(false, EMessageType.Error, message, title, statusCode);

    private static ResultResponse Create(bool isSucceed, EMessageType type, string message, string title, int statusCode)
        => new() { IsSucceed = isSucceed, StatusCode = statusCode, Message = ToMessage(type, message, title) };

    private static ResultResponse<T> Create<T>(T? data, bool isSucceed, EMessageType type, string message, string title, int statusCode)
        => new() { IsSucceed = isSucceed, StatusCode = statusCode, Message = ToMessage(type, message, title), Data = data };

    private static MessageDto? ToMessage(EMessageType type, string body, string title)
        => body.Length == 0 ? null : new MessageDto(type, body, title);
}
