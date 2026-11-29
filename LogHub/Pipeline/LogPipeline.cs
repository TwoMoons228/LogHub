using LogHub.Core;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Reading;
using LogHub.Writing;

namespace LogHub.Pipeline;

/// <summary>
/// Собирает слои в один проход: чтение → разбор → фильтрация → форматирование → запись.
/// Здесь только порядок шагов и счётчики; каждое правило живёт в своём классе.
/// </summary>
public sealed class LogPipeline
{
    private readonly ILogReader _reader;
    private readonly LogLineParser _parser;
    private readonly LogLevelFilter _filter;
    private readonly LogEntryFormatter _formatter;
    private readonly IReadOnlyList<ILogSink> _sinks;

    public LogPipeline(
        ILogReader reader,
        LogLineParser parser,
        LogLevelFilter filter,
        LogEntryFormatter formatter,
        IEnumerable<ILogSink> sinks)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        _parser = parser ?? throw new ArgumentNullException(nameof(parser));
        _filter = filter ?? throw new ArgumentNullException(nameof(filter));
        _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        _sinks = (sinks ?? throw new ArgumentNullException(nameof(sinks))).ToArray();
    }

    public ProcessingStats Run()
    {
        int read = 0;
        int written = 0;
        int skipped = 0;

        foreach (string line in _reader.ReadLines())
        {
            read++;
            if (!_parser.TryParse(line, out LogEntry entry))
            {
                skipped++;
                continue;
            }

            if (!_filter.Accepts(entry))
            {
                skipped++;
                continue;
            }

            string formatted = _formatter.Format(entry);
            foreach (ILogSink sink in _sinks)
            {
                sink.Write(formatted);
            }

            written++;
        }

        return new ProcessingStats(read, written, skipped);
    }
}
