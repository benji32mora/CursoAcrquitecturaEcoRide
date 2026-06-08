using EcoRide.Api.Request;
using EcoRide.Application;
using EcoRide.Application.Common.Behaviors;
using EcoRide.Application.Common.interfaces;
using EcoRide.Application.Trips.Commands;
using EcoRide.Application.Trips.Consumers;
using EcoRide.Application.Trips.Queries;
using EcoRide.Domain.Factories;
using EcoRide.Infrastructure;
using EcoRide.Infrastructure.Persistence;
using EcoRide.Infrastructure.Persistence.Repositories;
using EcoRide.Infrastructure.Trips;
using FluentValidation;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructuraServices(builder);

builder.AddSqlServerDbContext<EcoRideDBContext>("EcoRideSqlDb");

builder.Services.AddValidatorsFromAssemblyContaining<EcoRide.Application.Validators.CreateTripRequestValidator>();

builder.Services.AddScoped<IDbConnection>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("EcoRideSqlDb");
    return new SqlConnection(connectionString);
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(typeof(StartTripCommand).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
});

builder.Services.AddScoped<ITripQueries, DapperTripQueries>();
builder.Services.AddScoped<ITripRepository, TripRepository>();
builder.Services.AddScoped<ITripFactory, TripFactory>();
builder.Services.AddScoped<IUnitWork, UnitWork>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<TripStartedCosumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(new Uri("amqp://guest:guest@localhost:5672"));
        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddHostedService<EcoRide.Infrastructure.Persistence.Outbox.ProcessOutboxMessagesJob>();

var app = builder.Build();

app.UseMiddleware<EcoRide.Api.Middlewares.ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => {
        options.SwaggerEndpoint("/openapi/v1.json", "EcoRide API V1"); 
        options.RoutePrefix = "swagger"; // Esto permite entrar escribiendo /swagger en la URL
    });

    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<EcoRideDBContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrio un error al aplicar las migraciones al inicio");
    }
}

app.UseHttpsRedirection();

app.MapPost("/api/trips", async (CreateTripRequest request, IMediator mediatR) =>
{
    var command = new StartTripCommand(
        request.UserId,
        request.Latitude,
        request.Longitude,
        request.Battery,
        request.VehicleType);

    Guid tripId = await mediatR.Send(command);

    return Results.Created($"/api/trips/{tripId}", new {Id = tripId});

});

app.MapGet("/api/trips/{id:guid}", async (Guid id, IMediator mediator) =>
{
    var query = new GetTripByIdQuery(id);

    TripDto? trip = await mediator.Send(query);

    return trip is null ?
        Results.NotFound(new { Message = $"El viaje con Id {id} no fue encontrdo." }) :
        Results.Ok(trip);
});

//app.MapPost("/api/trips", (CreateTripRequest request) =>
//{
//    var mockTripId = Guid.NewGuid();
//    return Results.Created($"/api/trips{mockTripId}", new { Id = mockTripId, Status = "Create" });
//});

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
