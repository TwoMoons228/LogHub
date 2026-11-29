namespace LogHub.Importing;

/// <summary>
/// Скелет импорта по шаблонному методу: открыть → прочитать → разобрать → закрыть.
/// Шаги «прочитать» и «разобрать» абстрактные, валидация — хук с реализацией по умолчанию.
/// </summary>
public abstract class LogImportTemplate : ILogImporter
{
    /// <summary>
    /// Шаблонный метод. Намеренно не virtual: порядок шагов — часть контракта,
    /// переопределять его наследникам нельзя, иначе скелет перестанет быть общим.
    /// </summary>
    public ImportResult Import()
    {
        List<string> lines = new();
        int rejected = 0;
        Open();
        try
        {
            foreach (string raw in ReadRaw())
            {
                if (!IsValid(raw))
                {
                    rejected++;
                    continue;
                }

                string? canonical = ParseRaw(raw);
                if (canonical is null)
                {
                    rejected++;
                    continue;
                }

                lines.Add(canonical);
            }
        }
        finally
        {
            Close();
        }

        return new ImportResult(lines, rejected);
    }

    /// <summary>Открыть источник: файл, поток, соединение.</summary>
    protected abstract void Open();

    /// <summary>Прочитать строки источника в его собственном формате.</summary>
    protected abstract IEnumerable<string> ReadRaw();

    /// <summary>Преобразовать строку источника в канонический формат варианта 1.</summary>
    protected abstract string? ParseRaw(string raw);

    /// <summary>
    /// Хук: отсекает строки, которые источник считает негодными. По умолчанию
    /// достаточно непустой строки, и импортёры об этом не знают, пока не переопределят.
    /// </summary>
    protected virtual bool IsValid(string rawLine) => !string.IsNullOrWhiteSpace(rawLine);

    /// <summary>Закрыть источник и освободить ресурсы.</summary>
    protected abstract void Close();
}
