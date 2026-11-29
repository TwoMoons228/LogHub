namespace LogHub.Writing;

/// <summary>
/// Приёмник готовых строк лога. Интерфейс оправдан: реализаций несколько (консоль, файл, запись в память
/// для тестов) и они подменяются конфигурацией, а не наследованием.
/// </summary>
public interface ILogSink : IDisposable
{
    void Write(string formattedEntry);
}
