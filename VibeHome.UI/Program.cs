using VibeHome.Application.Interfaces;
using VibeHome.Infrastructure.HttpServices;
using Microsoft.AspNetCore.Authentication.Cookies;
using VibeHome.Infrastructure.HttpServices.Recipes;
using VibeHome.Infrastructure.HttpServices.GasTracker;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor(options =>
{
    options.DetailedErrors = true;
    options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(3);
    options.JSInteropDefaultCallTimeout = TimeSpan.FromMinutes(1);
    options.MaxBufferedUnacknowledgedRenderBatches = 10;
});

// Configure SignalR with better transport options
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
    options.MaximumReceiveMessageSize = 32 * 1024; // 32KB
});

builder.Services.AddSingleton<VibeHome.UI.Shared.NotificationService>();

// Cookie sign-in: each browser holds its own login.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "VibeHome.Auth";
        options.LoginPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// Configure HttpClient for API calls for local or production for testing or not
string apiBaseUrl = string.Empty;
#if LOCAL
    apiBaseUrl = builder.Configuration["VibeHomeApi:UseLocal"] ?? "";
#else
    apiBaseUrl = builder.Configuration["VibeHomeApi:BaseUrl"] ?? "";
#endif

var apiKey = builder.Configuration["VibeHomeApi:ApiKey"] ?? "TestAPI";

// Helper action to configure all API HttpClients with the same settings
Action<HttpClient> configureApiClient = client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
    client.Timeout = TimeSpan.FromSeconds(30);
};

// Register typed HttpClients for all services
#region Chore Domain
builder.Services.AddHttpClient<IChoreItemService, ChoreItemHttpService>(configureApiClient);
builder.Services.AddHttpClient<IChoreCompletionService, ChoreCompletionHttpService>(configureApiClient);
builder.Services.AddHttpClient<IKidService, KidHttpService>(configureApiClient);
builder.Services.AddHttpClient<IKidsChoreLocationService, KidsChoreLocationHttpService>(configureApiClient);
builder.Services.AddHttpClient<IUserService, UserHttpService>(configureApiClient);
builder.Services.AddHttpClient<IWeeklyPaymentStatusService, WeeklyPaymentStatusHttpService>(configureApiClient);
#endregion End Chore Domain

#region Workout Domain
builder.Services.AddHttpClient<ICardioSessionService, CardioSessionHttpService>(configureApiClient);
builder.Services.AddHttpClient<ICardioTypeService, CardioTypeHttpService>(configureApiClient);
builder.Services.AddHttpClient<IWeightTrainingSessionService, WeightTrainingSessionHttpService>(configureApiClient);
builder.Services.AddHttpClient<IWorkoutTypeService, WorkoutTypeHttpService>(configureApiClient);
builder.Services.AddHttpClient<IWorkoutLocationService, WorkoutLocationHttpService>(configureApiClient);
#endregion End Workout Domain

#region Weight Journal Domain
builder.Services.AddHttpClient<IJournalEntryService, JournalEntryHttpService>(configureApiClient);
#endregion End Weight Journal Domain

#region Recipe
// Recipe Domain HttpClients
builder.Services.AddHttpClient<IReportService, ReportHttpService>(configureApiClient);
builder.Services.AddHttpClient<IRecipeService, RecipeHttpService>(configureApiClient);
builder.Services.AddHttpClient<IIngredientService, IngredientHttpService>(configureApiClient);
builder.Services.AddHttpClient<IUnitTypeService, UnitTypeHttpService>(configureApiClient);
builder.Services.AddHttpClient<IRecipeIngredientService, RecipeIngredientHttpService>(configureApiClient);
builder.Services.AddHttpClient<IRecipeInstructionService, RecipeInstructionHttpService>(configureApiClient);
builder.Services.AddHttpClient<IRecipeFavoriteService, RecipeFavoriteHttpService>(configureApiClient);
#endregion End Recipe

#region Gas Tracker
builder.Services.AddHttpClient<ICarService, CarHttpService>(configureApiClient);
builder.Services.AddHttpClient<IGasTypeService, GasTypeHttpService>(configureApiClient);
builder.Services.AddHttpClient<IGasStationService, GasStationHttpService>(configureApiClient);
builder.Services.AddHttpClient<IGasEntryService, GasEntryHttpService>(configureApiClient);
#endregion End Gas Tracker

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
