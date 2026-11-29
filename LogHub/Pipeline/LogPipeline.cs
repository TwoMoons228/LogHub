using LogHub.Core;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Parsing;
using LogHub.Writing;

namespace LogHub.Pipeline;

/// <summary>
/// Собирает слои в один проход: импорт → разбор → фильтрация → форматирование → запись.
/// Источник подставляется Стратегией, поэтому конвейер не знает, откуда пришли строки.
/// </summary>
public sealed class LogPipeline
{
    private readonly ILogImporter _importer;
    private readonly LogLineParser _parser;
    private readonly LogLevelFilter _filter;
    private readonly LogEntryFormatter _formatter;
    private readonly IReadOnlyList<ILogSink> _sinks;

    public LogPipeline(
        ILogImporter importer,
        LogLineParser parser,
        LogLevelFilter filter,
        LogEntryFormatter formatter,
        IEnumerable<ILogSink> sinks)
    {
        _importer = importer ?? throw new ArgumentNullException(nameof(importer));
        _parser = parser ?? throw new ArgumentNullException(nameof(parser));
        _filter = filter ?? throw new ArgumentNullException(nameof(filter));
        _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        _sinks = (sinks ?? throw new ArgumentNullException(nameof(sinks))).ToArray();
    }

    public ProcessingStats Run()
    {
        ImportResult import = _importer.Import();

        int read = import.Lines.Count + import.Rejected;
        int skipped = import.Rejected;
        int written = 0;

        foreach (string line in import.Lines)
        {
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
