using System.Diagnostics;
using UniversityEvents.Api.Exceptions;
using UniversityEvents.Api.Models;

namespace UniversityEvents.Api.Services;

/// <summary>Tədbirləri yaddaşda saxlayan və biznes qaydalarını yoxlayan servis.</summary>
public class EventService : IEventService
{
    private readonly List<Event> _events = new();
    private readonly object _lock = new();
    private readonly IEventLogger _logger;
    private int _nextId = 1;

    public EventService(IEventLogger logger)
    {
        _logger = logger;
    }

    // 1) Yeni tədbir əlavə etmək
    public Event AddEvent(CreateEventRequest request)
    {
        const string operation = "Add Event";
        try
        {
            ValidateEvent(request.Name, request.EventDate, request.MaxParticipants);

            Event created;
            lock (_lock)
            {
                created = new Event
                {
                    Id = _nextId++,
                    Name = request.Name!.Trim(),
                    EventDate = request.EventDate,
                    MaxParticipants = request.MaxParticipants
                };
                _events.Add(created);
            }

            _logger.Log(operation, "Success");
            return created;
        }
        catch (Exception ex)
        {
            _logger.Log(operation, $"Error: {ex.Message}");
            throw; // xətanı itirmirik, middleware-ə ötürürük
        }
        finally
        {
            Debug.WriteLine($"[{operation}] əməliyyatı tamamlandı.");
        }
    }

    // 2) Bütün tədbirləri göstərmək
    public IReadOnlyList<Event> GetAll()
    {
        const string operation = "List Events";
        try
        {
            lock (_lock)
            {
                var result = _events.ToList();
                _logger.Log(operation, $"Success ({result.Count} tədbir)");
                return result;
            }
        }
        catch (Exception ex)
        {
            _logger.Log(operation, $"Error: {ex.Message}");
            throw;
        }
        finally
        {
            Debug.WriteLine($"[{operation}] əməliyyatı tamamlandı.");
        }
    }

    // 3) ID-yə görə tədbiri tapmaq
    public Event FindById(string? rawId)
    {
        const string operation = "Find Event";
        try
        {
            if (!int.TryParse(rawId, out var id))
                throw new InvalidIdFormatException(rawId);

            Event? found;
            lock (_lock)
            {
                found = _events.FirstOrDefault(e => e.Id == id);
            }

            if (found is null)
                throw new EventNotFoundException(id);

            _logger.Log(operation, "Success");
            return found;
        }
        catch (Exception ex)
        {
            _logger.Log(operation, $"Error: {ex.Message}");
            throw;
        }
        finally
        {
            Debug.WriteLine($"[{operation}] əməliyyatı tamamlandı.");
        }
    }

    // 4) Tədbir məlumatlarını yoxlamaq
    private static void ValidateEvent(string? name, DateTime eventDate, int maxParticipants)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidEventException("Tədbirin adı boş ola bilməz.");

        if (maxParticipants <= 0)
            throw new InvalidEventException("Maksimum iştirakçı sayı 0-dan böyük olmalıdır.");

        if (eventDate.Date < DateTime.Today)
            throw new InvalidEventException("Tədbirin tarixi keçmiş tarix ola bilməz.");
    }

    // ------------------------------------------------------------------
    // DEBUGGING ÜÇÜN QƏSDƏN YARADILMIŞ XƏTA (Tapşırıq 6)
    // Tədbir yoxdursa count = 0 olur və DivideByZeroException baş verir.
    // Debug bitəndən sonra aşağıdakı "DÜZƏLİŞ" sətrini aktiv edin.
    // ------------------------------------------------------------------
    public double GetAverageParticipants()
    {
        int total = 0;
        int count = _events.Count;

        foreach (var e in _events)
        {
            total += e.MaxParticipants;
        }

        // DÜZƏLİŞ: if (count == 0) return 0;
        return total / count; // <-- BREAKPOINT bura qoyulur
    }
}
