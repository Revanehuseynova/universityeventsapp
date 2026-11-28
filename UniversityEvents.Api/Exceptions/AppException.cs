namespace UniversityEvents.Api.Exceptions;

/// <summary>
/// Proqramın "gözlənilən" xətalarının əsas sinfi.
/// Middleware bu tipi görəndə HTTP status kodunu və başlığı buradan götürür.
/// </summary>
public abstract class AppException : Exception
{
    public int StatusCode { get; }
    public string Title { get; }

    protected AppException(int statusCode, string title, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }
}
