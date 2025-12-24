using Healthcare.Application.Interfaces;
using Healthcare.Application.Services;
using Healthcare.Domain.Exceptions;
using Healthcare.Infrastructure.Persistence;
using Healthcare.Web.Middlewares;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// REGISTER SERVICES

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<IClock>(sp =>
{
    if (builder.Environment.IsDevelopment())
    {
        return new FakeClock
        {
            Now = DateTime.Today.AddHours(7)
        };
    }

    return new SystemClock();
});

builder.Services.AddScoped<AvailabilityService>();
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<DoctorScheduleService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);

    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Healthcare Appointment API",
        Version = "v1",
        Description = "API for doctor availability and appointment booking with concurrency control"
    });
});


// BUILD APP

var app = builder.Build();

// MIDDLEWARE

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Healthcare API v1");
    });
}

app.UseExceptionHandler(a =>
{
    a.Run(async context =>
    {
        var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        context.Response.StatusCode = error switch
        {
            BadRequestException => 400,
            ConflictException => 409,
            NotFoundException => 404,
            _ => 500
        };

        await context.Response.WriteAsJsonAsync(new
        {
            error = error?.Message
        });
    });
});

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.Run();
