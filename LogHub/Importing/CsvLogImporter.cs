using System.Text;
using LogHub.Configuration;

namespace LogHub.Importing;

/// <summary>
/// Второй источник: CSV с разделителем «;». Переопределяет хук валидации —
/// строка обязана содержать ровно три поля, иначе в канонический формат её не превратить.
/// Остальные импортёры о существовании хука не знают.
/// </summary>
public sealed class CsvLogImporter : LogImportTemplate
{
    private readonly Func<TextReader> _openSource;
    private TextReader? _reader;

    public CsvLogImporter(LogHubConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        string path = config.InputPath;
        _openSource = () => new StreamReader(path, Encoding.UTF8);
    }

    /// <summary>
    /// Чтение из готового потока: нужно тестам, чтобы проверить подмену стратегии
    /// без файла, и пригодится для потоковой загрузки.
    /// </summary>
    public CsvLogImporter(TextReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        _openSource = () => reader;
    }

    protected override void Open() => _reader = _openSource();

    protected override IEnumerable<string> ReadRaw()
    {
        if (_reader is null)
        {
            throw new InvalidOperationException("Источник не открыт.");
        }

        _reader.ReadLine(); // заголовок timestamp;level;message
        string? line;
        while ((line = _reader.ReadLine()) is not null)
        {
            yield return line;
        }
    }

    protected override bool IsValid(string rawLine) => CsvLogRow.IsValid(rawLine);

    protected override string? ParseRaw(string raw) => CsvLogRow.ToCanonical(raw);

    protected override void Close()
    {
        _reader?.Dispose();
        _reader = null;
    }
}
