using System.Globalization;
using System.Text.RegularExpressions;
using LogHub.Core;

namespace LogHub.Parsing;

/// <summary>
/// Разбор одной строки формата варианта 1: «[дата] УРОВЕНЬ сообщение».
/// Интерфейса нет: реализация одна, подменять её нечем — фильтр по другому формату
/// означает другой источник, а не другую реализацию парсера этого формата.
/// </summary>
public sealed class LogLineParser
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss";

    private readonly Regex _pattern = new(
        @"^\[(?<ts>[^\]]+)\]\s+(?<level>[A-Z]+)\s+(?<msg>.*)$",
        RegexOptions.Compiled);

    /// <summary>
    /// Возвращает false для строк, которые не являются записью лога: без скобок, с неизвестным
    /// уровнем, с датой в другом формате, с пустым сообщением.
    /// </summary>
    public bool TryParse(string line, out LogEntry entry)
    {
        entry = null!;

        Match match = _pattern.Match(line);
        if (!match.Success)
        {
            return false;
        }

        if (!DateTime.TryParseExact(
                match.Groups["ts"].Value,
                TimestampFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime timestamp))
        {
            return false;
        }

        if (!LogLevelTokens.TryParse(match.Groups["level"].Value, out LogLevel level))
        {
            return false;
        }

        string message = match.Groups["msg"].Value;
        if (message.Length == 0)
        {
            return false;
        }

        entry = new LogEntry(timestamp, level, message);
        return true;
    }
}
