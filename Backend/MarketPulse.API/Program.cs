
using Microsoft.EntityFrameworkCore;
using MarketPulse.Infrastructure.Persistence;
using MarketPulse.Application.Interfaces.Instruments;
using MarketPulse.Application.Services.Instruments;
using MarketPulse.Infrastructure.Repositories;
using MarketPulse.API.Models;
using MarketPulse.API.Middleware;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Serilog.Formatting.Compact;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var logFilePath = Path.Combine(
    builder.Environment.ContentRootPath,
    "Logs",
    "marketpulse-.json");

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "MarketPulse.API")
        .WriteTo.Console()
        .WriteTo.File(
            new CompactJsonFormatter(),
            logFilePath,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14,
            shared: true);
});

var connectionString =
    builder.Configuration.GetConnectionString("MarketPulseDb");

builder.Services.AddDbContext<MarketPulseDbContext>(options =>
    options.UseMySQL(connectionString!));

// Dependency Injection
builder.Services.AddScoped<IInstrumentRepository, InstrumentRepository>();
builder.Services.AddScoped<IInstrumentService, InstrumentService>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                x => x.Key,
                x => x.Value!.Errors
                    .Select(e => e.ErrorMessage)
                    .ToArray());

        var response = new ApiErrorResponse(
            StatusCodes.Status400BadRequest,
            "One or more validation errors occurred.",
            context.HttpContext.TraceIdentifier,
            errors);

        return new BadRequestObjectResult(response);
    };
});
var app = builder.Build();

// global exception middleware
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Logging Middleware
app.UseSerilogRequestLogging();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
