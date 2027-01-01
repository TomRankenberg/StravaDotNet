using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading.Channels;
using Contracts.Interfaces;
using Data.BusinessLogic;
using Data.Models.Strava;

namespace StravaDotNet.Components.Services;

public sealed record ActivityRetrievalJobStatus(
    Guid JobId,
    string Status,
    string Stage,
    int Current,
    int? Total,
    string? Error,
    DateTimeOffset UpdatedAtUtc);

public interface IActivityRetrievalJobService
{
    Guid Enqueue(string token, long after, long? before);
    bool TryGetStatus(Guid jobId, out ActivityRetrievalJobStatus status);
}

public sealed class ActivityRetrievalJobService(
    IServiceScopeFactory scopeFactory,
    ILogger<ActivityRetrievalJobService> logger) : BackgroundService, IActivityRetrievalJobService
{
    private readonly Channel<ActivityRetrievalRequest> queue = Channel.CreateUnbounded<ActivityRetrievalRequest>();
    private readonly ConcurrentDictionary<Guid, ActivityRetrievalJobStatus> jobs = new();

    public Guid Enqueue(string token, long after, long? before)
    {
        RemoveExpiredJobs();

        Guid jobId = Guid.NewGuid();
        jobs[jobId] = new ActivityRetrievalJobStatus(jobId, "Queued", "Waiting to start", 0, null, null, DateTimeOffset.UtcNow);
        if (!queue.Writer.TryWrite(new ActivityRetrievalRequest(jobId, token, after, before)))
        {
            jobs.TryRemove(jobId, out _);
            throw new InvalidOperationException("The activity retrieval job could not be queued.");
        }

        return jobId;
    }

    public bool TryGetStatus(Guid jobId, out ActivityRetrievalJobStatus status) => jobs.TryGetValue(jobId, out status!);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (ActivityRetrievalRequest request in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await ProcessJobAsync(request, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                UpdateStatus(request.JobId, "Failed", "Application stopped before retrieval completed", 0, null, "The application stopped while the job was running.");
                throw;
            }
            catch (StravaRateLimitException exception)
            {
                string safeError = "Strava rate limit reached. Retry after " + exception.RetryAfterUtc.ToString("O") + ".";
                logger.LogWarning("Activity retrieval job {JobId} is rate limited until {RetryAfterUtc}", request.JobId, exception.RetryAfterUtc);
                UpdateStatus(request.JobId, "RateLimited", "Waiting for Strava rate limit reset", 0, null, safeError);
            }
            catch (Exception exception)
            {
                string safeError = exception.Message.Replace(request.Token, "[redacted]", StringComparison.Ordinal);
                logger.LogError("Activity retrieval job {JobId} failed with {ExceptionType}: {Error}", request.JobId, exception.GetType().Name, safeError);
                UpdateStatus(request.JobId, "Failed", "Retrieval failed", 0, null, safeError);
            }
        }
    }

    private async Task ProcessJobAsync(ActivityRetrievalRequest request, CancellationToken stoppingToken)
    {
        UpdateStatus(request.JobId, "Running", "Retrieving activity list", 0, null, null);

        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        IStravaService stravaService = scope.ServiceProvider.GetRequiredService<IStravaService>();
        ISavingService savingService = scope.ServiceProvider.GetRequiredService<ISavingService>();
        IUnitOfWork unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        string? activitiesJson = await stravaService.RetrieveActivities(
            request.Token,
            request.After,
            request.Before,
            new InlineProgress<int>(current => UpdateStatus(request.JobId, "Running", "Retrieving activity list", current, null, null)));
        if (activitiesJson == null)
        {
            throw new InvalidOperationException("Strava returned no activity response.");
        }

        List<DetailedActivity>? activities = JsonSerializer.Deserialize<List<DetailedActivity>>(activitiesJson);
        if (activities == null)
        {
            throw new JsonException("Strava returned an invalid activity list.");
        }

        UpdateStatus(request.JobId, "Running", "Saving activity details", 0, activities.Count, null);
        await savingService.SaveActivities(
            activitiesJson,
            request.Token,
            new InlineProgress<int>(current => UpdateStatus(request.JobId, "Running", "Saving activity details", current, activities.Count, null)));

        List<long?> activityIds = unitOfWork.Activities.GetAllActivityIds();
        List<long?> activityIdsWithStreams = await unitOfWork.StreamSets.GetAllActivityIdsFromStreamSetsAsync();
        List<long?> activityIdsMissingStreams = activityIds.Where(id => !activityIdsWithStreams.Contains(id)).ToList();
        DataSaver dataSaver = new(unitOfWork);

        UpdateStatus(request.JobId, "Running", "Retrieving activity streams", 0, activityIdsMissingStreams.Count, null);
        for (int index = 0; index < activityIdsMissingStreams.Count; index++)
        {
            stoppingToken.ThrowIfCancellationRequested();
            long? activityId = activityIdsMissingStreams[index];
            IStreamSet? streamSet = await stravaService.GetStreamsForActivity(activityId, request.Token);
            if (streamSet == null)
            {
                throw new InvalidOperationException($"Failed to retrieve streams for activity ID {activityId}.");
            }

            await dataSaver.SaveStreams((StreamSet)streamSet, activityId);
            UpdateStatus(request.JobId, "Running", "Retrieving activity streams", index + 1, activityIdsMissingStreams.Count, null);
        }

        UpdateStatus(request.JobId, "Completed", "Retrieval complete", activityIdsMissingStreams.Count, activityIdsMissingStreams.Count, null);
    }

    private void UpdateStatus(Guid jobId, string status, string stage, int current, int? total, string? error)
    {
        jobs[jobId] = new ActivityRetrievalJobStatus(jobId, status, stage, current, total, error, DateTimeOffset.UtcNow);
    }

    private void RemoveExpiredJobs()
    {
        DateTimeOffset cutoff = DateTimeOffset.UtcNow.AddHours(-24);
        foreach ((Guid jobId, ActivityRetrievalJobStatus status) in jobs)
        {
            if (status.UpdatedAtUtc < cutoff && status.Status is "Completed" or "Failed")
            {
                jobs.TryRemove(jobId, out _);
            }
        }
    }

    private sealed record ActivityRetrievalRequest(Guid JobId, string Token, long After, long? Before);

    private sealed class InlineProgress<T>(Action<T> report) : IProgress<T>
    {
        public void Report(T value) => report(value);
    }
}
