namespace LogHub.Core;

/// <summary>
/// Уровень важности записи. Порядок значений задаёт порядок фильтрации.
/// </summary>
public enum LogLevel
{
    Debug = 0,
    Info = 1,
    Warn = 2,
    Error = 3,
    Critical = 4,
}

/// <summary>
/// Преобразование между уровнем и токеном формата источника.
/// Отдельный класс, потому что имя уровня в логе и имя константы в коде — разные вещи:
/// в файле допустим только WARN, а не Warning.
/// </summary>
public static class LogLevelTokens
{
    public static bool TryParse(string token, out LogLevel level)
    {
        switch (token)
        {
            case "DEBUG":
                level = LogLevel.Debug;
                return true;
            case "INFO":
                level = LogLevel.Info;
                return true;
            case "WARN":
                level = LogLevel.Warn;
                return true;
            case "ERROR":
                level = LogLevel.Error;
                return true;
            case "CRITICAL":
                level = LogLevel.Critical;
                return true;
            default:
                level = default;
                return false;
        }
    }

    public static string ToToken(this LogLevel level) => level switch
    {
        LogLevel.Debug => "DEBUG",
        LogLevel.Info => "INFO",
        LogLevel.Warn => "WARN",
        LogLevel.Error => "ERROR",
        LogLevel.Critical => "CRITICAL",
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Неизвестный уровень."),
    };
}
