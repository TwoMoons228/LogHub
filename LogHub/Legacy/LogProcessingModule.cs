// АНТИПРИМЕР. Реконструкция god-класса из _AntiPatterns/GodObject/LogProcessingModule.cs
// учебного репозитория. Учебный репозиторий недоступен, поэтому класс восстановлен по
// описанию из практикума: чтение config, соединение с БД через заглушку, разбор строки
// регуляркой, фильтр по уровню, форматирование, switch по приёмнику, запись.
// Комментарии «НАРУШЕНИЕ» проставлены только у части проблем: остальные ищутся самостоятельно.

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace LogHub.Legacy;

// НАРУШЕНИЕ ISP: «толстый» интерфейс. Audit() не нужен ни конвейеру, ни консольному
// клиенту, но любой реализатор обязан его объявить.
public interface ILogModule
{
    void Init(string configPath);

    void Process();

    void Flush();

    void Audit(string action);
}

// НАРУШЕНИЕ SRP: класс одновременно отвечает за конфигурацию, соединение с БД,
// разбор формата, фильтрацию, форматирование, выбор приёмника и запись.
public class LogProcessingModule : ILogModule
{
    private readonly Regex _linePattern = new(
        @"^\[(?<ts>[^\]]+)\]\s+(?<level>[A-Z]+)\s+(?<msg>.*)$",
        RegexOptions.Compiled);

    private string _inputPath = string.Empty;
    private string _outputPath = "out.log";
    private int _minLevel = 1;
    private string _sinkType = "console";
    private DbConnectionStub? _db;
    private int _read;
    private int _written;
    private int _skipped;

    public void Init(string configPath)
    {
        // НАРУШЕНИЕ DIP: путь к файлу и класс File зашиты внутрь метода.
        string[] settings = File.ReadAllLines(configPath, Encoding.UTF8);
        foreach (string raw in settings)
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            int separator = line.IndexOf('=');
            if (separator < 0)
            {
                continue;
            }

            string key = line[..separator].Trim();
            string value = line[(separator + 1)..].Trim();

            switch (key)
            {
                case "input":
                    _inputPath = value;
                    break;
                case "minLevel":
                    _minLevel = ParseMinLevel(value);
                    break;
                case "sink":
                    _sinkType = value;
                    break;
                case "output":
                    _outputPath = value;
                    break;
            }
        }

        // НАРУШЕНИЕ DIP: конкретное подключение создаётся внутри класса,
        // подменить его в тесте нельзя.
        _db = new DbConnectionStub("Server=localhost;Database=loghub;User Id=loghub;");
        _db.Open();
    }

    public void Process()
    {
        if (_db is null)
        {
            throw new InvalidOperationException("Сначала вызовите Init().");
        }

        string[] lines = File.ReadAllLines(_inputPath, Encoding.UTF8);
        StreamWriter? file = null;
        try
        {
            foreach (string line in lines)
            {
                _read++;
                if (!Validate(line))
                {
                    _skipped++;
                    continue;
                }

                Match match = _linePattern.Match(line);
                if (!match.Success)
                {
                    _skipped++;
                    continue;
                }

                if (!DateTime.TryParseExact(
                        match.Groups["ts"].Value,
                        "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime timestamp))
                {
                    _skipped++;
                    continue;
                }

                if (!TryGetLevel(match.Groups["level"].Value, out int level))
                {
                    _skipped++;
                    continue;
                }

                string message = match.Groups["msg"].Value;
                if (message.Length == 0)
                {
                    _skipped++;
                    continue;
                }

                if (level < _minLevel)
                {
                    _skipped++;
                    continue;
                }

                string formatted = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:yyyy-MM-dd HH:mm:ss} [{1}] {2}",
                    timestamp,
                    LevelName(level),
                    message);

                // НАРУШЕНИЕ OCP: новый приёмник требует правки этого switch.
                switch (_sinkType)
                {
                    case "console":
                        Console.WriteLine(formatted);
                        break;
                    case "file":
                        file ??= new StreamWriter(_outputPath, append: false, Encoding.UTF8);
                        file.WriteLine(formatted);
                        break;
                    default:
                        throw new ArgumentException($"Неизвестный приёмник: {_sinkType}");
                }

                // НАРУШЕНИЕ SRP: обработка лога заодно пишет в аудит БД.
                _db.Audit("write");
                _written++;
            }
        }
        finally
        {
            file?.Dispose();
        }

        Console.WriteLine($"Обработано: {_read}, записано: {_written}, пропущено: {_skipped}");
    }

    public void Flush()
    {
        _db?.Dispose();
        _db = null;
    }

    // НАРУШЕНИЕ ISP: метод из «толстого» интерфейса реализован заглушкой.
    public void Audit(string action) => throw new NotSupportedException("Аудит в модуле не реализован.");

    protected virtual bool Validate(string line) => line.Length > 0;

    private static int ParseMinLevel(string value) => value.ToUpperInvariant() switch
    {
        "DEBUG" => 0,
        "INFO" => 1,
        "WARN" => 2,
        "ERROR" => 3,
        "CRITICAL" => 4,
        _ => 1,
    };

    private static bool TryGetLevel(string token, out int level)
    {
        switch (token)
        {
            case "DEBUG":
                level = 0;
                return true;
            case "INFO":
                level = 1;
                return true;
            case "WARN":
                level = 2;
                return true;
            case "ERROR":
                level = 3;
                return true;
            case "CRITICAL":
                level = 4;
                return true;
            default:
                level = -1;
                return false;
        }
    }

    private static string LevelName(int level) => level switch
    {
        0 => "DEBUG",
        1 => "INFO",
        2 => "WARN",
        3 => "ERROR",
        4 => "CRITICAL",
        _ => "UNKNOWN",
    };
}

// НАРУШЕНИЕ LSP: наследник обещает то же поведение, что и базовый класс,
// но отказывается выполнять его контракт — бросает исключение из переопределения.
public sealed class SecureProcessingModule : LogProcessingModule
{
    protected override bool Validate(string line) =>
        throw new NotSupportedException("Валидация отключена в защищённом режиме.");
}

// Заглушка подключения к БД: имитирует зависимость от инфраструктуры.
public sealed class DbConnectionStub : IDisposable
{
    public DbConnectionStub(string connectionString) => ConnectionString = connectionString;

    public string ConnectionString { get; }

    public bool IsOpen { get; private set; }

    public void Open() => IsOpen = true;

    public void Audit(string action)
    {
        if (!IsOpen)
        {
            throw new InvalidOperationException("Соединение с БД не открыто.");
        }
    }

    public void Dispose() => IsOpen = false;
}
