namespace LogHub.Reading;

/// <summary>
/// Источник строк лога. Интерфейс оправдан: реализаций две и они реально подменяются —
/// файл в рабочем режиме, память в тестах.
/// </summary>
public interface ILogReader
{
    IReadOnlyList<string> ReadLines();
}
