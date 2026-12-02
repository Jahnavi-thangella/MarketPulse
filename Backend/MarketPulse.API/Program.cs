
using Microsoft.EntityFrameworkCore;
using MarketPulse.Infrastructure.Persistence;
using MarketPulse.Application.Interfaces.Instruments;
using MarketPulse.Application.Services.Instruments;
using MarketPulse.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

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

var app = builder.Build();

// Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
