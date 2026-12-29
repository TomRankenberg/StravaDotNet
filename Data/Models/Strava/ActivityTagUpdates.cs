using System.Text.Json.Serialization;

namespace Data.Models.Strava;

public class ActivityTagUpdates
{
    [JsonPropertyName("WithPet")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WithPet { get; set; }

    [JsonPropertyName("Recovery")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Recovery { get; set; }

    [JsonPropertyName("Competition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Competition { get; set; }

    [JsonPropertyName("ForACause")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ForACause { get; set; }

    [JsonPropertyName("Commute")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Commute { get; set; }
}
