using Microsoft.Extensions.Options;
using MongoDB.Driver;

using MapApplication.Api.Interfaces;
using MapApplication.Api.Repositories;

using MapApplication.Api.Configuration;
using MapApplication.Api.Data;

using MapApplication.Api.Services;

using MapApplication.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Controllers
builder.Services.AddControllers();

builder.Services.AddSingleton<MongoDbContext>();

// Repositories
builder.Services.AddScoped<
    IPolygonRepository,
    PolygonRepository>();

builder.Services.AddScoped<
    IObjectRepository,
    ObjectRepository>();

    // Services
builder.Services.AddScoped<
    IPolygonService, PolygonService>();

builder.Services.AddScoped<
    IObjectService, ObjectService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MongoDB configuration
builder.Services
    .AddOptions<MongoDbSettings>()
    .Bind(builder.Configuration.GetSection(
        MongoDbSettings.SectionName))
    .Validate(settings =>
        !string.IsNullOrWhiteSpace(settings.ConnectionString) &&
        !string.IsNullOrWhiteSpace(settings.DatabaseName) &&
        !string.IsNullOrWhiteSpace(settings.PolygonsCollectionName) &&
        !string.IsNullOrWhiteSpace(settings.ObjectsCollectionName),
        "MongoDB configuration is incomplete.")
    .ValidateOnStart();

// MongoDB Client
builder.Services.AddSingleton<IMongoClient>(provider =>
{
    var settings = provider
        .GetRequiredService<IOptions<MongoDbSettings>>()
        .Value;

    return new MongoClient(settings.ConnectionString);
});

// MongoDB Context
builder.Services.AddSingleton<MongoDbContext>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();