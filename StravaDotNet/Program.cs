using Contracts.Interfaces;
using Data.Context;
using Data.Models;
using Data.Repos;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using StravaDotNet;
using StravaDotNet.Components;
using StravaDotNet.Components.Services;
using Auth0.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMudServices();
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseNpgsql(builder.Configuration["DBSettings:ConnectionString"]).LogTo(Console.WriteLine, LogLevel.Information));
builder.Services.AddAuth0WebAppAuthentication(options =>
{
    options.Domain = builder.Configuration["Auth0:Domain"];
    options.ClientId = builder.Configuration["Auth0:ClientId"];
    options.ClientSecret = builder.Configuration["Auth0:ClientSecret"];
});
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthState>();

builder.Services.AddScoped<IStravaUserRepo, StravaUserRepo>();
builder.Services.AddScoped<IActivitiesRepo, ActivitiesRepo>();
builder.Services.AddScoped<IAthleteRepo, AthleteRepo>();
builder.Services.AddScoped<IMapRepo, MapRepo>();
builder.Services.AddScoped<ISegmentRepo, SegmentRepo>();
builder.Services.AddScoped<ISegmentEffortRepo, SegmentEffortRepo>();
builder.Services.AddScoped<IStreamSetRepo, StreamSetRepo>();
builder.Services.AddScoped<ITimeStreamRepo, TimeStreamRepo>();
builder.Services.AddScoped<IDistanceStreamRepo, DistanceStreamRepo>();
builder.Services.AddScoped<ILatLngStreamRepo, LatLngStreamRepo>();
builder.Services.AddScoped<ISmoothGradeStreamRepo, SmoothGradeStreamRepo>();
builder.Services.AddScoped<IMovingStreamRepo, MovingStreamRepo>();
builder.Services.AddScoped<ITemperatureStreamRepo, TemperatureStreamRepo>();
builder.Services.AddScoped<IPowerStreamRepo, PowerStreamRepo>();
builder.Services.AddScoped<ICadenceStreamRepo, CadenceStreamRepo>();
builder.Services.AddScoped<IHeartrateStreamRepo, HeartrateStreamRepo>();
builder.Services.AddScoped<ISmoothVelocityStreamRepo, SmoothVelocityStreamRepo>();
builder.Services.AddScoped<IAltitudeStreamRepo, AltitudeStreamRepo>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configure HttpClientHandler to skip certificate validation in development
// This is needed for self-signed certificates when using docker-compose
HttpMessageHandler CreateHttpClientHandler()
{
    var handler = new HttpClientHandler();
    if (builder.Environment.IsDevelopment())
    {
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
    }
    return handler;
}

builder.Services.AddHttpClient<DetailedActivityService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetSection("AppSettings")["BaseAddress"]);
})
.ConfigurePrimaryHttpMessageHandler(CreateHttpClientHandler);

builder.Services.AddHttpClient<SegmentEffortService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetSection("AppSettings")["BaseAddress"]);
})
.ConfigurePrimaryHttpMessageHandler(CreateHttpClientHandler);

builder.Services.AddHttpClient<StatsService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetSection("AppSettings")["BaseAddress"]);
})
.ConfigurePrimaryHttpMessageHandler(CreateHttpClientHandler);
builder.Services.AddScoped<HeatmapService>();
builder.Services.AddScoped<DataRetrievalService>();
builder.Services.AddScoped<PlottingHelperService>();
builder.Services.AddScoped<ISavingService, SavingService>();
builder.Services.AddSingleton<ActivityRetrievalJobService>();
builder.Services.AddSingleton<IActivityRetrievalJobService>(services => services.GetRequiredService<ActivityRetrievalJobService>());
builder.Services.AddHostedService(services => services.GetRequiredService<ActivityRetrievalJobService>());
builder.Services.AddHttpClient<IAuthService, AuthService>();
builder.Services.AddHttpClient<IStravaService, StravaService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient();
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.Configure<RazorPagesOptions>(options => options.RootDirectory = "/Components/Pages");

var baseUrl = builder.Configuration["BaseAddress"];
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();  // Trust any proxy
    options.KnownProxies.Clear();   // Trust any proxy
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    database.Database.Migrate();
}

app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapControllers();
app.MapRazorPages(); // Ensure Razor Pages are mapped

app.Run();