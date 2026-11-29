using System.Globalization;

namespace LogHub.Importing;

/// <summary>
/// Правила строки CSV, вынесенные из импортёра: отсюда их можно проверить тестом,
/// не создавая файл на диске.
/// </summary>
public static class CsvLogRow
{
    public const char Separator = ';';

    public static bool IsValid(string rawLine) =>
        !string.IsNullOrWhiteSpace(rawLine) && rawLine.Split(Separator).Length == 3;

    public static string? ToCanonical(string raw)
    {
        string[] fields = raw.Split(Separator);
        if (fields.Length != 3)
        {
            return null;
        }

        string timestamp = fields[0].Trim();
        string level = fields[1].Trim().ToUpperInvariant();
        string message = fields[2].Trim();
        if (timestamp.Length == 0 || level.Length == 0 || message.Length == 0)
        {
            return null;
        }

        return string.Format(CultureInfo.InvariantCulture, "[{0}] {1} {2}", timestamp, level, message);
    }
}
