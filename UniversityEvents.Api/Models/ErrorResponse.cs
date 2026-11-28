namespace UniversityEvents.Api.Models;

/// <summary>İstifadəçiyə qaytarılan xəta cavabı. Stack trace daxil DEYİL.</summary>
public record ErrorResponse(int Status, string Title, string Message, string TraceId);
