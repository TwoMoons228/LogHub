using System.Text;

namespace LogHub.Reading;

/// <summary>
/// Чтение лога из файла целиком. Потоковое чтение появится в работе про импорт:
/// здесь важно было отделить ввод-вывод от разбора.
/// </summary>
public sealed class FileLogReader : ILogReader
{
    private readonly string _path;

    public FileLogReader(string path) => _path = path;

    public IReadOnlyList<string> ReadLines() => File.ReadAllLines(_path, Encoding.UTF8);
}
