using System.Text.Json.Serialization;

namespace ClinicIn.Domain.Enums;

// Sent as text, the frontend picks the notification style from it.
[JsonConverter(typeof(JsonStringEnumConverter<EMessageType>))]
public enum EMessageType
{
    [JsonStringEnumMemberName("success")] Success,
    [JsonStringEnumMemberName("warn")] Warn,
    [JsonStringEnumMemberName("error")] Error,
    [JsonStringEnumMemberName("info")] Info
}
