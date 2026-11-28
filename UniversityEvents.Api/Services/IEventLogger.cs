namespace UniversityEvents.Api.Services;

public interface IEventLogger
{
    /// <summary>events-log.txt faylına bir sətir yazır: tarix | əməliyyat | nəticə.</summary>
    void Log(string operation, string result);
}
