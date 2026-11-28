using UniversityEvents.Api.Models;

namespace UniversityEvents.Api.Services;

public interface IEventService
{
    Event AddEvent(CreateEventRequest request);
    IReadOnlyList<Event> GetAll();
    Event FindById(string? rawId);
    double GetAverageParticipants();
}
