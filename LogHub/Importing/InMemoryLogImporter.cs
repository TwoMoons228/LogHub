namespace LogHub.Importing;

/// <summary>
/// Источник в памяти. Нужен тестам: конвейер проверяется без диска. Хук не переопределён.
/// </summary>
public sealed class InMemoryLogImporter : LogImportTemplate
{
    private readonly IReadOnlyList<string> _lines;

    public InMemoryLogImporter(params string[] lines) => _lines = lines;

    public InMemoryLogImporter(IEnumerable<string> lines) => _lines = lines.ToArray();

    protected override void Open()
    {
    }

    protected override IEnumerable<string> ReadRaw() => _lines;

    protected override string? ParseRaw(string raw) => raw;

    protected override void Close()
    {
    }
}
