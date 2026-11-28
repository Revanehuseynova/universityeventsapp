namespace UniversityEvents.Api.Exceptions;

/// <summary>Daxil edilən ID ilə tədbir tapılmadıqda atılır.</summary>
public class EventNotFoundException : AppException
{
    public EventNotFoundException(int id)
        : base(StatusCodes.Status404NotFound, "Tədbir tapılmadı", $"ID={id} olan tədbir tapılmadı.")
    {
    }
}
