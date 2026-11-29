namespace LogHub.Configuration;

/// <summary>
/// Классический Одиночка: приватный конструктор и статическая точка доступа.
/// Оставлен намеренно — чтобы показать на тестах, чем он хуже регистрации в контейнере.
/// </summary>
public sealed class ClassicConfigService : IConfigService
{
    private static readonly Lazy<ClassicConfigService> InstanceHolder = new(() => new ClassicConfigService());

    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);

    private ClassicConfigService()
    {
    }

    public static ClassicConfigService Instance => InstanceHolder.Value;

    public string? GetValue(string key) => _values.TryGetValue(key, out string? value) ? value : null;

    public void SetValue(string key, string value) => _values[key] = value;

    /// <summary>
    /// Сброс состояния. Нужен только тестам, которые демонстрируют зависимость от порядка;
    /// в рабочем коде такого метода быть не должно — именно поэтому синглтон и неудобен.
    /// </summary>
    public static void ResetForTests() => Instance._values.Clear();
}
