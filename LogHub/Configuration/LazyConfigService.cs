namespace LogHub.Configuration;

/// <summary>
/// Одиночка через <see cref="Lazy{T}"/>: потокобезопасная инициализация без ручной блокировки
/// и без двойной проверки. Остальные проблемы статической точки доступа при этом сохраняются.
/// </summary>
public sealed class LazyConfigService : IConfigService
{
    private static readonly Lazy<LazyConfigService> InstanceHolder =
        new(() => new LazyConfigService(), LazyThreadSafetyMode.ExecutionAndPublication);

    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);

    private LazyConfigService()
    {
    }

    public static LazyConfigService Instance => InstanceHolder.Value;

    public string? GetValue(string key) => _values.TryGetValue(key, out string? value) ? value : null;

    public void SetValue(string key, string value) => _values[key] = value;

    public static void ResetForTests() => Instance._values.Clear();
}
