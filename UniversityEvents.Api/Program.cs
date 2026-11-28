using Microsoft.AspNetCore.Mvc;
using UniversityEvents.Api.Middleware;
using UniversityEvents.Api.Models;
using UniversityEvents.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Yanlış JSON / tip uyğunsuzluğu olduqda da eyni formatda cavab qaytarılsın.
        options.InvalidModelStateResponseFactory = ctx =>
            new BadRequestObjectResult(new ErrorResponse(
                400, "Yanlış sorğu", "Sorğunun məzmunu düzgün formatda deyil.",
                ctx.HttpContext.TraceIdentifier));
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Log faylı layihə qovluğunda yaranır: events-log.txt
var logPath = Path.Combine(builder.Environment.ContentRootPath, "events-log.txt");
builder.Services.AddSingleton<IEventLogger>(new FileEventLogger(logPath));
builder.Services.AddSingleton<IEventService, EventService>();

var app = builder.Build();

// Ən yuxarıda olmalıdır ki, sonrakı hər şeydən çıxan xətanı tutsun.
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
