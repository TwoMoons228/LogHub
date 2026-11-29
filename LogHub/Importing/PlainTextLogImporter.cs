using System.Text;
using LogHub.Configuration;

namespace LogHub.Importing;

/// <summary>
/// Источник варианта 1: plain text, «[дата] УРОВЕНЬ сообщение». Хук валидации
/// не переопределён — импортёр принимает любую непустую строку, а формат проверяет парсер.
/// </summary>
public sealed class PlainTextLogImporter : LogImportTemplate
{
    private readonly string _path;
    private StreamReader? _reader;

    public PlainTextLogImporter(LogHubConfig config)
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

        string? line;
        while ((line = _reader.ReadLine()) is not null)
        {
            yield return line;
        }
    }

    protected override string? ParseRaw(string raw) => raw;

    protected override void Close()
    {
        _reader?.Dispose();
        _reader = null;
    }
}
