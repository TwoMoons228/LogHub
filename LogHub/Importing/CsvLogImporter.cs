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
    private readonly string _path;
    private StreamReader? _reader;

    public CsvLogImporter(LogHubConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        _path = config.InputPath;
    }

    protected override void Open() => _reader = new StreamReader(_path, Encoding.UTF8);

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
