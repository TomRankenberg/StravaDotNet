using Contracts.Interfaces;
using Data.BusinessLogic;
using Data.Models;
using Data.Models.Strava;
using Microsoft.AspNetCore.Mvc;
using StravaDotNet.Components.Services;

namespace StravaDotNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StravaController(IStravaUserRepo userRepo, IUnitOfWork unitOfWork, IConfiguration configuration,
        IAuthService authService, IStravaService stravaService,
        IActivityRetrievalJobService retrievalJobService) : ControllerBase
    {
        private string? Token { get; set; }

        [HttpGet]
        [Route("GetActivitiesAsync")]
        public async Task<IActionResult> GetActivitiesAsync(
            [FromQuery] bool retrieveAll = false,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null)
        {
            if (from.HasValue != to.HasValue)
            {
                return BadRequest("Both from and to dates are required for a date-range retrieval.");
            }
            if (from.HasValue && from.Value > to!.Value)
            {
                return BadRequest("The from date must be on or before the to date.");
            }

            IStravaUser? stravaUser = await userRepo.GetUserByIdAsync(1);
            if (stravaUser == null || string.IsNullOrWhiteSpace(stravaUser.AccessToken))
            {
                return Unauthorized("A valid Strava access token is required.");
            }
            Token = stravaUser.AccessToken;

            long after;
            long? before = null;
            if (from.HasValue && to.HasValue)
            {
                DateTime fromUtc = from.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                DateTime toExclusiveUtc = to.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                after = new DateTimeOffset(fromUtc).ToUnixTimeSeconds() - 1;
                before = new DateTimeOffset(toExclusiveUtc).ToUnixTimeSeconds();
            }
            else
            {
                DateTime activityRangeStart = new DateTime(2015, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                DateTime latestActivityTime = retrieveAll
                    ? activityRangeStart
                    : await unitOfWork.Activities.GetLatestActivityTimeAsync() ?? activityRangeStart;
                after = new DateTimeOffset(latestActivityTime).ToUnixTimeSeconds();
            }

            Guid jobId = retrievalJobService.Enqueue(stravaUser.AccessToken, after, before);
            return AcceptedAtAction(nameof(GetActivityRetrievalJobStatus), new { jobId }, new { jobId });
        }

        [HttpGet]
        [Route("GetActivityRetrievalJobStatus/{jobId:guid}")]
        public IActionResult GetActivityRetrievalJobStatus(Guid jobId)
        {
            return retrievalJobService.TryGetStatus(jobId, out ActivityRetrievalJobStatus status)
                ? Ok(status)
                : NotFound();
        }

        [HttpGet]
        [Route("GetStreamsAsync")]
        public async Task<IActionResult> GetStreamsAsync()
        {
            DataSaver dataSaver = new(unitOfWork);
            List<long?> activityIds = unitOfWork.Activities.GetAllActivityIds();
            List<long?> activityIdsFromStreams = await unitOfWork.StreamSets.GetAllActivityIdsFromStreamSetsAsync();
            foreach (long? activityId in activityIds)
            {
                if (!activityIdsFromStreams.Contains(activityId))
                {
                    try
                    {
                        IStreamSet? streamResult = await stravaService.GetStreamsForActivity(activityId, Token);
                        if (streamResult != null)
                        {
                            await dataSaver.SaveStreams((StreamSet)streamResult, activityId);
                        }
                        else
                        {
                            return BadRequest($"Failed to retrieve streams for activity ID: {activityId}");
                        }
                    }
                    catch (StravaRateLimitException exception)
                    {
                        Response.Headers.RetryAfter = Math.Max(0, (int)Math.Ceiling(exception.RetryAfter.TotalSeconds)).ToString();
                        return StatusCode(StatusCodes.Status429TooManyRequests, new
                        {
                            error = "Strava rate limit reached.",
                            retryAfterUtc = exception.RetryAfterUtc
                        });
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        return BadRequest($"Failed to retrieve streams for activity ID: {activityId}");
                    }
                }
            }
            return Ok();
        }

        [HttpGet]
        [Route("ConnectToStrava")]
        public IActionResult ConnectToStrava()
        {
            string clientId = configuration["StravaUser:ClientId"];
            string baseUrl = configuration["AppSettings:PublicBaseAddress"] ?? configuration["AppSettings:BaseAddress"];
            string redirectUri = $"{baseUrl}/api/Strava/StravaCallback";
            string state = Guid.NewGuid().ToString();

            var stravaAuthUrl = $"https://www.strava.com/oauth/authorize?client_id={clientId}&response_type=code&redirect_uri={Uri.EscapeDataString(redirectUri)}&scope=read,activity:read_all&state={state}";
            return new JsonResult(new { url = stravaAuthUrl });
        }

        // Callback endpoint to handle the response from Strava
        [HttpGet]
        [Route("StravaCallback")]
        public async Task<IActionResult> StravaCallback(string state, string code, string scope)
        {
            if (string.IsNullOrEmpty(code))
            {
                return BadRequest("Missing authorization code.");
            }

            // Exchange the authorization code for an access token
            var token = await authService.GetAccessTokenAsync(code);
            if (token == null)
            {
                return BadRequest("Error getting access token.");
            }
            else
            {
                Token = token.access_token;
                IStravaUser stravaUser = await userRepo.GetUserByIdAsync(1);

                if (stravaUser == null)
                {
                    stravaUser = new StravaUser
                    {
                        UserId = 1,
                        AccessToken = token.access_token,
                        RefreshToken = token.refresh_token,
                        AccessTokenExpiresAt = token.expires_at.ToString()
                    };
                    await userRepo.AddUserAsync(stravaUser);
                }
                else
                {
                    stravaUser.AccessToken = token.access_token;
                    stravaUser.RefreshToken = token.refresh_token;
                    stravaUser.AccessTokenExpiresAt = token.expires_at.ToString();
                    await userRepo.UpdateUserAsync(stravaUser);
                }
            }

            // Return HTML that closes the window
            string html = @"
                <html>
                    <head>
                        <title>Strava Authentication</title>
                    </head>
                    <body>
                        <script>
                            window.close();
                        </script>
                        <p>You can close this window.</p>
                    </body>
                </html>";
            return Content(html, "text/html");
        }
    }
}