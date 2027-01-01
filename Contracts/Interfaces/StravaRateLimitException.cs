using System.Net;

namespace Contracts.Interfaces
{
    public sealed class StravaRateLimitException : Exception
    {
        public StravaRateLimitException(DateTimeOffset retryAfterUtc)
            : base("Strava is currently rate limiting requests. Please retry after the returned reset time.")
        {
            RetryAfterUtc = retryAfterUtc;
        }

        public DateTimeOffset RetryAfterUtc { get; }

        public TimeSpan RetryAfter => RetryAfterUtc > DateTimeOffset.UtcNow
            ? RetryAfterUtc - DateTimeOffset.UtcNow
            : TimeSpan.Zero;

        public HttpStatusCode StatusCode => HttpStatusCode.TooManyRequests;
    }
}
