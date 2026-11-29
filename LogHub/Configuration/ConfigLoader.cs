using System.Globalization;
using System.Text;
using LogHub.Core;

namespace LogHub.Configuration;

/// <summary>
/// Читает файл настроек вида «ключ=значение». Единственное место, которое знает про формат config.txt:
/// если формат сменится, например на YAML, правится только этот класс.
/// </summary>
public static class ConfigLoader
{
    public static LogHubConfig Load(string path) => Parse(File.ReadAllLines(path, Encoding.UTF8));

    /// <summary>
    /// Разбор строк конфигурации. Отдельный метод нужен, чтобы проверять настройки без файла.
    /// </summary>
    public static LogHubConfig Parse(IEnumerable<string> lines)
    {
        LogHubConfig config = new();
        foreach (string raw in lines)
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

            config = key switch
            {
                "input" => config with { InputPath = value },
                "source" => config with { SourceName = value },
                "minLevel" => config with { MinLevel = ParseLevel(value) },
                "sink" => config with { SinkName = value },
                "output" => config with { OutputPath = value },
                "maxFileSizeKb" => config with { MaxFileSizeBytes = ParseSizeKb(value) },
                _ => config,
            };
        }

        return config;
    }

    private static LogLevel ParseLevel(string value) =>
        LogLevelTokens.TryParse(value.ToUpperInvariant(), out LogLevel level) ? level : LogLevel.Info;

    private static long ParseSizeKb(string value) =>
        long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long kilobytes) && kilobytes > 0
            ? kilobytes * 1024
            : 256 * 1024;
}
