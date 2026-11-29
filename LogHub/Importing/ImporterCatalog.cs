using System.Reflection;
using LogHub.Configuration;

namespace LogHub.Importing;

/// <summary>
/// Выбор источника по имени из конфигурации. Тот же приём, что и с приёмниками:
/// новый импортёр — новый файл, регистрация не правится. Импортёры без конструктора
/// (LogHubConfig) в каталог не попадают: их создают вручную (например, для тестов).
/// </summary>
public sealed class ImporterCatalog
{
    private const string NameSuffix = "LogImporter";

    private readonly IReadOnlyDictionary<string, Type> _types;

    private ImporterCatalog(IReadOnlyDictionary<string, Type> types) => _types = types;

    public IEnumerable<string> AvailableNames => _types.Keys;

    public static ImporterCatalog FromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        Dictionary<string, Type> types = new(StringComparer.OrdinalIgnoreCase);
        foreach (Type type in assembly.GetTypes())
        {
            if (type.IsAbstract || !typeof(ILogImporter).IsAssignableFrom(type) || type == typeof(ILogImporter))
            {
                continue;
            }

            if (type.GetConstructor(new[] { typeof(LogHubConfig) }) is null)
            {
                continue;
            }

            types[KeyFor(type.Name)] = type;
        }

        return new ImporterCatalog(types);
    }

    public ILogImporter Create(string name, LogHubConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        if (!_types.TryGetValue(name, out Type? type))
        {
            throw new ArgumentException(
                $"Неизвестный источник: {name}. Доступны: {string.Join(", ", _types.Keys.Order(StringComparer.Ordinal))}.",
                nameof(name));
        }

        return (ILogImporter)Activator.CreateInstance(type, config)!;
    }

    public static string KeyFor(string typeName) =>
        typeName.EndsWith(NameSuffix, StringComparison.Ordinal)
            ? typeName[..^NameSuffix.Length].ToLowerInvariant()
            : typeName.ToLowerInvariant();
}
