using System.Text.Json.Serialization;

namespace Contracts.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ActivityTag
{
    WithPet,
    Recovery,
    Competition,
    ForACause,
    Commute
}
