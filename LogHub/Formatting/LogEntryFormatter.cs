using System.Globalization;
using LogHub.Core;

namespace LogHub.Formatting;

/// <summary>
/// Приводит запись к строке вывода: «гггг-ММ-дд чч:мм:сс [УРОВЕНЬ] сообщение».
/// Меняется при смене требований к представлению, а не к разбору или доставке.
/// </summary>
public sealed class LogEntryFormatter
{
    public string Format(LogEntry entry) => string.Format(
        CultureInfo.InvariantCulture,
        "{0:yyyy-MM-dd HH:mm:ss} [{1}] {2}",
        entry.Timestamp,
        entry.Level.ToToken(),
        entry.Message);
}
