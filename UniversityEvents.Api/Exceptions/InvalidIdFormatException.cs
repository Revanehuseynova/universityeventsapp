namespace UniversityEvents.Api.Exceptions;

/// <summary>ID rəqəm formatında olmadıqda atılır.</summary>
public class InvalidIdFormatException : AppException
{
    public InvalidIdFormatException(string? rawValue)
        : base(StatusCodes.Status400BadRequest, "Yanlış ID formatı", $"ID rəqəm olmalıdır. Daxil edilən dəyər: '{rawValue}'.")
    {
    }
}
