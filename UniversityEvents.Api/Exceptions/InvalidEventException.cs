namespace UniversityEvents.Api.Exceptions;

/// <summary>
/// Tədbirin adı, iştirakçı sayı və ya tarixi düzgün olmadıqda atılır.
/// </summary>
public class InvalidEventException : AppException
{
    public InvalidEventException(string message)
        : base(StatusCodes.Status400BadRequest, "Yanlış tədbir məlumatı", message)
    {
    }
}
