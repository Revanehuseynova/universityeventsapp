namespace UniversityEvents.Api.Models;

/// <summary>Universitet tədbirini təmsil edən model.</summary>
public class Event
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public int MaxParticipants { get; set; }
}
