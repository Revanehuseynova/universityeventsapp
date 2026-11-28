namespace UniversityEvents.Api.Services;

/// <summary>Əməliyyatları events-log.txt faylına yazan sadə logger.</summary>
public class FileEventLogger : IEventLogger
{
    private readonly string _filePath;
    private readonly object _lock = new();

    public FileEventLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Log(string operation, string result)
    {
        // Sətir formatı: 2026-11-28 10:30 | Add Event | Success
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operation} | {result}";

        try
        {
            lock (_lock) // eyni anda bir neçə sorğu gələ bilər
            {
                File.AppendAllText(_filePath, line + Environment.NewLine);
            }
        }
        catch (Exception)
        {
            // Log faylına yaza bilməmək əsas əməliyyatı dayandırmamalıdır.
        }
    }
}
