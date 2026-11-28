using UniversityEvents.Api.Exceptions;
using UniversityEvents.Api.Models;
using UniversityEvents.Api.Services;

namespace UniversityEvents.Api.Middleware;

/// <summary>
/// Bütün API üçün mərkəzləşdirilmiş xəta idarəetməsi.
/// Controller və servislərdən çıxan istənilən exception burada tutulur,
/// istifadəçiyə təhlükəsiz JSON cavabı qaytarılır (stack trace GÖSTƏRİLMİR).
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _consoleLogger;
    private readonly IEventLogger _fileLogger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> consoleLogger,
        IEventLogger fileLogger)
    {
        _next = next;
        _consoleLogger = consoleLogger;
        _fileLogger = fileLogger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
        finally
        {
            _consoleLogger.LogDebug("{Method} {Path} sorğusu başa çatdı. Status: {Status}",
                context.Request.Method, context.Request.Path, context.Response.StatusCode);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (status, title, message) = ex switch
        {
            AppException app => (app.StatusCode, app.Title, app.Message),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "Yanlış sorğu",
                "Sorğunun məzmunu düzgün formatda deyil."),
            _ => (StatusCodes.Status500InternalServerError, "Daxili server xətası",
                "Gözlənilməz xəta baş verdi. Zəhmət olmasa bir azdan yenidən cəhd edin.")
        };

        if (ex is not AppException)
        {
            // Gözlənilməz xətalar: tam məlumat YALNIZ serverin logunda saxlanılır.
            _consoleLogger.LogError(ex, "Gözlənilməz xəta: {Method} {Path}",
                context.Request.Method, context.Request.Path);
            _fileLogger.Log($"{context.Request.Method} {context.Request.Path}",
                $"Error: {ex.GetType().Name} - {ex.Message}");
        }

        if (context.Response.HasStarted)
        {
            // Cavab artıq göndərilməyə başlayıbsa, status dəyişmək olmaz; bağlantını kəsirik.
            context.Abort();
            return;
        }

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(
            new ErrorResponse(status, title, message, context.TraceIdentifier));
    }
}
