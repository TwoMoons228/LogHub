namespace LogHub.Configuration;

/// <summary>
/// Обычный класс: публичный конструктор, состояние в экземпляре, время жизни задаёт
/// контейнер. Никакой статики — поэтому тесты не зависят от порядка выполнения.
/// </summary>
public sealed class ConfigService : IConfigService
{
    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);

    public ConfigService()
    {
    }

    public ConfigService(IEnumerable<KeyValuePair<string, string>> initial)
    {
        ArgumentNullException.ThrowIfNull(initial);
        foreach (KeyValuePair<string, string> pair in initial)
        {
            _values[pair.Key] = pair.Value;
        }
    }

    public string? GetValue(string key) => _values.TryGetValue(key, out string? value) ? value : null;

    public void SetValue(string key, string value) => _values[key] = value;
}
