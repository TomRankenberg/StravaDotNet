using Contracts.Interfaces;
using Data.Models.Strava;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace StravaDotNet.Components.Services
{
    public class StravaService(HttpClient client, IStravaUserRepo userRepo) : IStravaService
    {
        private const int MaxRateLimitRetries = 3;

        public async Task<string?> RetrieveActivities(string? token, long after, long? before = null, IProgress<int>? progress = null)
        {
            string tokenString = $"?access_token={token}";
            string afterString = $"&after={after}";
            string beforeString = before.HasValue ? $"&before={before.Value}" : string.Empty;

            string activitiesToGet = "&per_page=50";
            int page = 1;
            string path = "https://www.strava.com/api/v3/athlete/activities/";
            string url = path + tokenString + activitiesToGet + $"&page={page}" + afterString + beforeString;

            using HttpResponseMessage firstResponse = await GetWithRateLimitRetryAsync(url);
            if (!firstResponse.IsSuccessStatusCode)
            {
                return null;
            }

            string data = await firstResponse.Content.ReadAsStringAsync();
            List<DetailedActivity>? activities = JsonSerializer.Deserialize<List<DetailedActivity>>(data);
            progress?.Report(activities?.Count ?? 0);

            while (activities != null && activities.Count == 50)
            {
                page++;
                url = path + tokenString + activitiesToGet + $"&page={page}" + afterString + beforeString;

                using HttpResponseMessage response = await GetWithRateLimitRetryAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    break;
                }

                data = await response.Content.ReadAsStringAsync();
                List<DetailedActivity>? extraActivities = JsonSerializer.Deserialize<List<DetailedActivity>>(data);
                if (extraActivities == null)
                {
                    break;
                }

                activities.AddRange(extraActivities);
                progress?.Report(activities.Count);
            }

            return JsonSerializer.Serialize(activities);
        }

        public async Task<string?> GetActivityById(long? activityId, string? token)
        {
            if (token == null)
            {
                IStravaUser stravaUser = await userRepo.GetUserByIdAsync(1);
                token = stravaUser.AccessToken;
            }

            string accessToken = $"&access_token={token}";
            string url = $"https://www.strava.com/api/v3/activities/{activityId}?include_all_efforts=true{accessToken}";

            using HttpResponseMessage response = await GetWithRateLimitRetryAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<IStreamSet?> GetStreamsForActivity(long? activityId, string? token)
        {
            if (token == null)
            {
                IStravaUser stravaUser = await userRepo.GetUserByIdAsync(1);
                token = stravaUser.AccessToken;
            }

            string accessToken = $"&access_token={token}";
            string url = $"https://www.strava.com/api/v3/activities/{activityId}/streams?keys=time,heartrate,distance,altitude,temp&key_by_type=true{accessToken}";

            using HttpResponseMessage response = await GetWithRateLimitRetryAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string data = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<StreamSet>(data);
        }

        private async Task<HttpResponseMessage> GetWithRateLimitRetryAsync(string url)
        {
            for (int attempt = 0; attempt <= MaxRateLimitRetries; attempt++)
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.StatusCode != HttpStatusCode.TooManyRequests)
                {
                    return response;
                }

                if (attempt == MaxRateLimitRetries)
                {
                    DateTimeOffset retryAfterUtc = GetRetryAfterUtc(response);
                    response.Dispose();
                    throw new StravaRateLimitException(retryAfterUtc);
                }

                TimeSpan delay = GetRetryDelay(response);
                response.Dispose();
                await Task.Delay(delay);
            }

            throw new InvalidOperationException("Strava rate-limit retry loop exited unexpectedly.");
        }

        private static DateTimeOffset GetRetryAfterUtc(HttpResponseMessage response)
        {
            TimeSpan delay = GetRetryDelay(response);
            return DateTimeOffset.UtcNow.Add(delay);
        }

        private static TimeSpan GetRetryDelay(HttpResponseMessage response)
        {
            if (response.Headers.RetryAfter != null)
            {
                if (response.Headers.RetryAfter.Delta.HasValue)
                {
                    return response.Headers.RetryAfter.Delta.Value;
                }

                if (response.Headers.RetryAfter.Date.HasValue)
                {
                    TimeSpan fromDate = response.Headers.RetryAfter.Date.Value - DateTimeOffset.UtcNow;
                    return fromDate > TimeSpan.Zero ? fromDate : TimeSpan.Zero;
                }
            }

            if (response.Headers.TryGetValues("X-RateLimit-Reset", out IEnumerable<string>? resetValues))
            {
                string? resetValue = resetValues.FirstOrDefault();
                if (long.TryParse(resetValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out long resetUnixSeconds))
                {
                    DateTimeOffset reset = DateTimeOffset.FromUnixTimeSeconds(resetUnixSeconds);
                    TimeSpan fromReset = reset - DateTimeOffset.UtcNow;
                    return fromReset > TimeSpan.Zero ? fromReset : TimeSpan.Zero;
                }
            }

            return TimeSpan.FromMinutes(15);
        }
    }
}
