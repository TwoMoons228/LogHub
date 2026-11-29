using LogHub.Configuration;

namespace LogHub.Writing;

/// <summary>
/// Вывод в стандартный поток. Имя класса по соглашению «<имя>LogSink» даёт ключ конфигурации «console».
/// </summary>
public sealed class ConsoleLogSink : ILogSink
{
    public ConsoleLogSink(LogHubConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
    }

    public void Write(string formattedEntry) => Console.WriteLine(formattedEntry);

    public void Dispose()
    {
        // Освобождать нечего: поток консоли принадлежит процессу, а не приёмнику.
    }
}
