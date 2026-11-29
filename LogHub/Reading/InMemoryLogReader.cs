namespace LogHub.Reading;

/// <summary>
/// Источник строк в памяти. Нужен тестам: они проверяют конвейер, не обращаясь к диску.
/// </summary>
public sealed class InMemoryLogReader : ILogReader
{
    private readonly IReadOnlyList<string> _lines;

    public InMemoryLogReader(params string[] lines) => _lines = lines;

    public InMemoryLogReader(IEnumerable<string> lines) => _lines = lines.ToArray();

    public IReadOnlyList<string> ReadLines() => _lines;
}
