using LogHub.Writing;

namespace LogHubTests.TestDoubles;

/// <summary>
/// Приёмник для тестов: складывает строки в список. Замена файлу и консоли —
/// поэтому тесты не обращаются к диску и не зависят от внешнего мира.
/// </summary>
public sealed class RecordingSink : ILogSink
{
    public List<string> Lines { get; } = new();

    public void Write(string formattedEntry) => Lines.Add(formattedEntry);

    public void Dispose()
    {
    }
}
