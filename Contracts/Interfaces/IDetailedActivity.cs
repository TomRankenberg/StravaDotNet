using Contracts.Enums;

namespace Contracts.Interfaces
{
    public interface IDetailedActivity
    {
        bool? _Private { get; set; }
        int? AchievementCount { get; set; }
        int? AthleteCount { get; set; }
        long AthleteId { get; set; }
        float? AverageSpeed { get; set; }
        float? AverageWatts { get; set; }
        float? Calories { get; set; }
        int? CommentCount { get; set; }
        bool? Commute { get; set; }
        string? Description { get; set; }
        string? DeviceName { get; set; }
        bool? DeviceWatts { get; set; }
        float? Distance { get; set; }
        int? ElapsedTime { get; set; }
        float? ElevHigh { get; set; }
        float? ElevLow { get; set; }
        string? EmbedToken { get; set; }
        string ExternalId { get; set; }
        bool? Flagged { get; set; }
        string? GearId { get; set; }
        bool? HasKudoed { get; set; }
        bool? HideFromHome { get; set; }
        long? Id { get; set; }
        string? IdStr { get; set; }
        float? Kilojoules { get; set; }
        int? KudosCount { get; set; }
        bool? Manual { get; set; }
        string MapId { get; set; }
        float? MaxSpeed { get; set; }
        int? MaxWatts { get; set; }
        int? MovingTime { get; set; }
        string Name { get; set; }
        int? PhotoCount { get; set; }
        string? SportType { get; set; }
        List<ActivityTag>? Tags { get; set; }
        string? Polyline { get; set; }
        DateTime? StartDate { get; set; }
        DateTime? StartDateLocal { get; set; }
        string Timezone { get; set; }
        float? TotalElevationGain { get; set; }
        int? TotalPhotoCount { get; set; }
        bool? Trainer { get; set; }
        string Type { get; set; }
        long? UploadId { get; set; }
        string? UploadIdStr { get; set; }
        int? WeightedAverageWatts { get; set; }
        int? WorkoutType { get; set; }

        string ToJson();
        string ToString();
    }
}