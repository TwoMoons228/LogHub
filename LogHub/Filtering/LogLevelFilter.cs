using LogHub.Core;

namespace LogHub.Filtering;

/// <summary>
/// Отсекает записи ниже заданного уровня. Одно правило — один класс; в работе про конвейер
/// такие правила станут звеньями цепочки обязанностей.
/// </summary>
public sealed class LogLevelFilter
{
    private readonly LogLevel _minLevel;

    public LogLevelFilter(LogLevel minLevel) => _minLevel = minLevel;

    public bool Accepts(LogEntry entry) => entry.Level >= _minLevel;
}
