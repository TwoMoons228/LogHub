namespace LogHub.Core;

/// <summary>
/// Разобранная запись лога. Только данные: разбор, фильтрация и форматирование живут в своих классах.
/// </summary>
public sealed record LogEntry(DateTime Timestamp, LogLevel Level, string Message);
