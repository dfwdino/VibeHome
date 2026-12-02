using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;
using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities;
using VibeHome.Infrastructure.Data;
using VibeHome.Infrastructure.Repositories;
using VibeHome.Infrastructure.Services;
using VibeHome.API.Middleware;
using VibeHome.Infrastructure.Services.Recipes;
using VibeHome.Domain.Entities.Recipes;
using VibeHome.Domain.Entities.GasTracker;
using VibeHome.Infrastructure.Services.GasTracker;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure OData
var modelBuilder = new ODataConventionModelBuilder();

// Register all entity sets for OData
modelBuilder.EntitySet<Kid>("Kids");
modelBuilder.EntitySet<KidsChoreLocation>("KidsChoreLocations");
modelBuilder.EntitySet<ChoreItem>("ChoreItems");
modelBuilder.EntitySet<ChoreCompletion>("ChoreCompletions");
modelBuilder.EntitySet<User>("Users");
modelBuilder.EntitySet<WeeklyPaymentStatus>("WeeklyPaymentStatuses");
modelBuilder.EntitySet<JournalEntry>("JournalEntries");
modelBuilder.EntitySet<ApiKey>("ApiKeys");
modelBuilder.EntitySet<WeightTrainingSession>("WeightTrainingSessions");
modelBuilder.EntitySet<CardioSession>("CardioSessions");
modelBuilder.EntitySet<WorkoutType>("WorkoutTypes");
modelBuilder.EntitySet<CardioType>("CardioTypes");
modelBuilder.EntitySet<WorkoutLocation>("WorkoutLocations");

// Recipe Domain entity sets
modelBuilder.EntitySet<Recipe>("Recipes");
modelBuilder.EntitySet<Ingredient>("Ingredients");
modelBuilder.EntitySet<UnitType>("UnitTypes");
modelBuilder.EntitySet<RecipeIngredient>("RecipeIngredients");
modelBuilder.EntitySet<RecipeInstruction>("RecipeInstructions");
modelBuilder.EntitySet<RecipeFavorite>("RecipeFavorites");

// Gas Tracker entity sets
modelBuilder.EntitySet<Car>("GasCars");
modelBuilder.EntitySet<GasType>("GasTypes");
modelBuilder.EntitySet<GasStation>("GasStations");
modelBuilder.EntitySet<GasEntry>("GasEntries");

builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)
        .AddRouteComponents("odata", modelBuilder.GetEdmModel()));

// Configure DbContext
builder.Services.AddDbContext<VibeHomeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register services
builder.Services.AddScoped<IKidService, KidService>();
builder.Services.AddScoped<IChoreItemService, ChoreItemService>();
builder.Services.AddScoped<IChoreCompletionService, ChoreCompletionService>();
builder.Services.AddScoped<IKidsChoreLocationService, KidsChoreLocationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IWeeklyPaymentStatusService, WeeklyPaymentStatusService>();
builder.Services.AddScoped<IJournalEntryService, JournalEntryService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IApiKeyService, ApiKeyService>();

// Recipe Domain services
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<IIngredientService, IngredientService>();
builder.Services.AddScoped<IUnitTypeService, UnitTypeService>();
builder.Services.AddScoped<IRecipeIngredientService, RecipeIngredientService>();
builder.Services.AddScoped<IRecipeInstructionService, RecipeInstructionService>();
builder.Services.AddScoped<IRecipeFavoriteService, RecipeFavoriteService>();

// Gas Tracker services
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IGasTypeService, GasTypeService>();
builder.Services.AddScoped<IGasStationService, GasStationService>();
builder.Services.AddScoped<IGasEntryService, GasEntryService>();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "VibeHome API", Version = "v1" });

    // Add API Key authentication to Swagger
    c.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "API Key authentication. Enter your API key in the text input below.",
        Name = "X-API-Key",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseCors();

// Use API Key Authentication Middleware
app.UseApiKeyAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
