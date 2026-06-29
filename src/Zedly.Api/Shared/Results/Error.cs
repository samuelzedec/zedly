using System.Text.Json.Serialization;

namespace Zedly.Api.Shared.Results;

public sealed class Error
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ErrorType Type { get; }

    public string Message { get; init; } = string.Empty;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string[]>? Details { get; init; }

    [JsonConstructor]
    public Error() { }

    public Error(
        ErrorType type,
        string message,
        Dictionary<string, string[]>? details = null)
    {
        Type = type;
        Message = message;
        Details = details;
    }

    public static Error NotFound(string message)
        => new(ErrorType.NotFound, message);

    public static Error BadRequest(string message, Dictionary<string, string[]>? details = null)
        => new(ErrorType.BadRequest, message, details);

    public static Error Conflict(string message)
        => new(ErrorType.Conflict, message);

    public static Error Unauthorized(string message)
        => new(ErrorType.Unauthorized, message);

    public static Error Forbidden(string message)
        => new(ErrorType.Forbidden, message);

    public static Error InternalServer(string message)
        => new(ErrorType.InternalServerError, message);
}