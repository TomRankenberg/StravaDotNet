using System.Net;
using System.Text.Json;
using Contracts.Interfaces;
using Data.Models.Strava;
using NSubstitute;
using StravaDotNet.Components.Services;
using Xunit;
using Assert = Xunit.Assert;

namespace StravaDotNetTests.Components.Services;

public class StravaServiceTests
{
    [Fact]
    public async Task RetrieveActivities_ContinuesUntilPageIsNotFull()
    {
        List<int> requestedPages = [];
        using HttpClient client = new(new StubHttpMessageHandler(request =>
        {
            int page = int.Parse(request.RequestUri!.Query.Split('&').Single(value => value.StartsWith("page=", StringComparison.Ordinal))[5..]);
            requestedPages.Add(page);

            int firstId = (page - 1) * 50 + 1;
            int activityCount = page switch
            {
                1 or 2 => 50,
                3 => 17,
                _ => 0
            };
            string content = JsonSerializer.Serialize(Enumerable.Range(firstId, activityCount).Select(id => new { id }));
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(content) };
        }));
        StravaService service = new(client, Substitute.For<IStravaUserRepo>());

        string? result = await service.RetrieveActivities("token", 0);
        List<DetailedActivity> activities = JsonSerializer.Deserialize<List<DetailedActivity>>(result!)!;

        Assert.Equal(new[] { 1, 2, 3 }, requestedPages);
        Assert.Equal(117, activities.Count);
        Assert.Equal(117, activities[^1].Id);
    }

    [Fact]
    public async Task RetrieveActivities_StopsWhenNextPageIsEmpty()
    {
        List<int> requestedPages = [];
        using HttpClient client = new(new StubHttpMessageHandler(request =>
        {
            int page = int.Parse(request.RequestUri!.Query.Split('&').Single(value => value.StartsWith("page=", StringComparison.Ordinal))[5..]);
            requestedPages.Add(page);
            string content = page == 1
                ? JsonSerializer.Serialize(Enumerable.Range(1, 50).Select(id => new { id }))
                : "[]";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(content) };
        }));
        StravaService service = new(client, Substitute.For<IStravaUserRepo>());

        string? result = await service.RetrieveActivities("token", 0);

        Assert.Equal(new[] { 1, 2 }, requestedPages);
        Assert.Equal(50, JsonSerializer.Deserialize<List<DetailedActivity>>(result!)!.Count);
    }

    [Fact]
    public async Task RetrieveActivities_ReturnsNullWhenLaterPageFails()
    {
        using HttpClient client = new(new StubHttpMessageHandler(request =>
        {
            int page = int.Parse(request.RequestUri!.Query.Split('&').Single(value => value.StartsWith("page=", StringComparison.Ordinal))[5..]);
            HttpStatusCode statusCode = page == 1 ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable;
            string content = page == 1
                ? JsonSerializer.Serialize(Enumerable.Range(1, 50).Select(id => new { id }))
                : string.Empty;
            return new HttpResponseMessage(statusCode) { Content = new StringContent(content) };
        }));
        StravaService service = new(client, Substitute.For<IStravaUserRepo>());

        string? result = await service.RetrieveActivities("token", 0);

        Assert.Null(result);
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responseFactory(request));
    }
}
