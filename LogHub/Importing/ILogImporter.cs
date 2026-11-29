namespace LogHub.Importing;

/// <summary>
/// Результат импорта: строки в каноническом формате варианта 1 и число строк,
/// отброшенных до разбора (хук валидации и неудачное преобразование).
/// </summary>
public sealed record ImportResult(IReadOnlyList<string> Lines, int Rejected);

/// <summary>
/// Источник логов. Интерфейс — точка подстановки Стратегии: реализаций три
/// (plain text, CSV, память), и выбор идёт по конфигурации в рантайме.
/// </summary>
public interface ILogImporter
{
    ImportResult Import();
}
