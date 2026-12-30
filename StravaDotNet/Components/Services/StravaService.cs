using Contracts.Interfaces;
using Data.Models.Strava;
using System.Text.Json;

namespace StravaDotNet.Components.Services
{
    public class StravaService(HttpClient client, IStravaUserRepo userRepo) : IStravaService
    {
        public async Task<string?> RetrieveActivities(string? token, long after, long? before = null, IProgress<int>? progress = null)
        {
            string tokenString = $"?access_token={token}";
            string afterString = $"&after={after}";
            string beforeString = before.HasValue ? $"&before={before.Value}" : string.Empty;

            string activitiesToGet = "&per_page=50";
            int page = 1;
            string numberOfPages = $"&page={page}";
            string path = "https://www.strava.com/api/v3/athlete/activities/";

            string url = path + tokenString + activitiesToGet + numberOfPages + afterString + beforeString;

            HttpResponseMessage response = await client.GetAsync(url);

            List<DetailedActivity>? activities = null;
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string data = response.Content.ReadAsStringAsync().Result;

                activities = JsonSerializer.Deserialize<List<DetailedActivity>>(data);
                progress?.Report(activities?.Count ?? 0);

                while (activities != null && activities.Count == 50)
                {
                    page++;
                    numberOfPages = $"&page={page}";
                    url = path + tokenString + activitiesToGet + numberOfPages + afterString + beforeString;
                    response = await client.GetAsync(url);
                    data = response.Content.ReadAsStringAsync().Result;
                    List<DetailedActivity>? extraActivities = JsonSerializer.Deserialize<List<DetailedActivity>>(data);
                    if (extraActivities == null)
                    {
                        break;
                    }
                    else
                    {
                        activities.AddRange(extraActivities);
                        progress?.Report(activities.Count);
                    }
                }
            }
            string activitiesJson = JsonSerializer.Serialize(activities);
            return activitiesJson;
        }

        public async Task<string?> GetActivityById(long? activityId, string? token)
        {
            if (token == null)
            {
                IStravaUser stravaUser = await userRepo.GetUserByIdAsync(1);
                token = stravaUser.AccessToken;
            }
            string accessToken = $"&access_token={token}";

            string path = $"https://www.strava.com/api/v3/activities/{activityId}?include_all_efforts=true";
            string url = path + accessToken;
            var response = await client.GetAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string activity = response.Content.ReadAsStringAsync().Result;
                return activity;
            }
            else
            {
                string data = response.Content.ReadAsStringAsync().Result;
                while (data.Contains("Rate Limit Exceeded"))
                {
                    Thread.Sleep(960000);// wait 16 minutes
                    response = await client.GetAsync(url);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        string activity = response.Content.ReadAsStringAsync().Result;
                        return activity;
                    }
                }
                return null;
            }
        }

        public async Task<IStreamSet?> GetStreamsForActivity(long? activityId, string? token)
        {
            if (token == null)
            {
                IStravaUser stravaUser = await userRepo.GetUserByIdAsync(1);
                token = stravaUser.AccessToken;
            }
            string accessToken = $"&access_token={token}";

            string path = $"https://www.strava.com/api/v3/activities/{activityId}/streams?keys=time,heartrate,distance,altitude,temp&key_by_type=true";
            string url = path + accessToken;
            var response = await client.GetAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                StreamSet? activity = JsonSerializer.Deserialize<StreamSet>(data);
                return activity;
            }
            else
            {
                string data = response.Content.ReadAsStringAsync().Result;
                while (data.Contains("Rate Limit Exceeded"))
                {
                    Thread.Sleep(960000);// wait 16 minutes
                    response = await client.GetAsync(url);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        data = response.Content.ReadAsStringAsync().Result;
                        StreamSet? activity = JsonSerializer.Deserialize<StreamSet>(data);
                        return activity;
                    }
                }
                return null;
            }
        }
    }
}