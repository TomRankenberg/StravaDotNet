using System.Text.Json.Serialization;

namespace Data.Models.Strava;

public class Waypoint
{
    [JsonPropertyName("latlng")]
    public List<float?>? Latlng { get; set; }

    [JsonPropertyName("target_latlng")]
    public List<float?>? TargetLatlng { get; set; }

    [JsonPropertyName("categories")]
    public List<string>? Categories { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("distance_into_route")]
    public float? DistanceIntoRoute { get; set; }
}
