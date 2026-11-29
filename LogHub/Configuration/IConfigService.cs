namespace LogHub.Configuration;

/// <summary>
/// Сервис настроек времени выполнения. Интерфейс нужен не «для солидности»: в ЛР 2
/// сравниваются три реализации, и тесты подставляют каждую из них в один и тот же код.
/// </summary>
public interface IConfigService
{
    string? GetValue(string key);

    void SetValue(string key, string value);
}
