namespace UniversityEvents.Api.Models;

/// <summary>Yeni tədbir yaratmaq üçün gələn sorğunun məzmunu.</summary>
public class CreateEventRequest
{
    public string? Name { get; set; }
    public DateTime EventDate { get; set; }
    public int MaxParticipants { get; set; }
}
