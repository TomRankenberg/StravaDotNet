using Contracts.Interfaces;
using Data.BusinessLogic;
using Data.Models.Strava;
using System.Text.Json;

namespace StravaDotNet.Components.Services
{
    public class SavingService(IUnitOfWork unitOfWork, IStravaService stravaService) : ISavingService
    {
        private readonly DataSaver dataSaver = new(unitOfWork);

        public async Task SaveActivities(string activitiesJson, string? token, IProgress<int>? progress = null)
        {
            List<DetailedActivity>? activities = JsonSerializer.Deserialize<List<DetailedActivity>>(activitiesJson);
            if (activities == null)
            {
                throw new JsonException("Failed to deserialize the activity list.");
            }

            for (int index = 0; index < activities.Count; index++)
            {
                DetailedActivity activity = activities[index];
                string? activityString = await stravaService.GetActivityById(activity.Id, token);
                if (activityString == null)
                {
                    throw new InvalidOperationException($"Failed to retrieve details for activity ID {activity.Id}.");
                }

                DetailedActivity? detailedActivity = JsonSerializer.Deserialize<DetailedActivity>(activityString);
                if (detailedActivity == null)
                {
                    throw new JsonException($"Failed to deserialize details for activity ID {activity.Id}.");
                }

                await dataSaver.SaveActivity(detailedActivity, detailedActivity.Athlete.Id);
                progress?.Report(index + 1);
            }
        }
    }
}