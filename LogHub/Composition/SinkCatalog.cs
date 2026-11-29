using System.Reflection;
using LogHub.Configuration;
using LogHub.Writing;

namespace LogHub.Composition;

/// <summary>
/// Находит приёмники по имени из конфигурации. Заменяет switch по типу приёмника:
/// новый приёмник — это новый файл с классом, реализующим ILogSink и имеющим конструктор
/// (LogHubConfig). Соглашение об именах: ConsoleLogSink → «console», FileLogSink → «file».
/// </summary>
public sealed class SinkCatalog
{
    private const string NameSuffix = "LogSink";

    private readonly IReadOnlyDictionary<string, Type> _types;

    private SinkCatalog(IReadOnlyDictionary<string, Type> types) => _types = types;

    public IEnumerable<string> AvailableNames => _types.Keys;

    public static SinkCatalog FromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        Dictionary<string, Type> types = new(StringComparer.OrdinalIgnoreCase);
        foreach (Type type in assembly.GetTypes())
        {
            if (type.IsAbstract || !typeof(ILogSink).IsAssignableFrom(type) || type == typeof(ILogSink))
            {
                continue;
            }

            if (type.GetConstructor(new[] { typeof(LogHubConfig) }) is null)
            {
                continue;
            }

            types[KeyFor(type.Name)] = type;
        }

        return new SinkCatalog(types);
    }

    public ILogSink Create(string name, LogHubConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        if (!_types.TryGetValue(name, out Type? type))
        {
            throw new ArgumentException(
                $"Неизвестный приёмник: {name}. Доступны: {string.Join(", ", _types.Keys.Order(StringComparer.Ordinal))}.",
                nameof(name));
        }

        return (ILogSink)Activator.CreateInstance(type, config)!;
    }

    public static string KeyFor(string typeName) =>
        typeName.EndsWith(NameSuffix, StringComparison.Ordinal)
            ? typeName[..^NameSuffix.Length].ToLowerInvariant()
            : typeName.ToLowerInvariant();
}
