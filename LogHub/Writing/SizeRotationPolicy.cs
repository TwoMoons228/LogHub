namespace LogHub.Writing;

/// <summary>
/// Правило ротации по размеру — требование варианта 1. Чистая логика без файлов:
/// поэтому проверяется тестами, которые не трогают диск.
/// </summary>
public sealed class SizeRotationPolicy
{
    public SizeRotationPolicy(long maxFileSizeBytes)
    {
        if (maxFileSizeBytes <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxFileSizeBytes),
                maxFileSizeBytes,
                "Предельный размер файла должен быть положительным.");
        }

        MaxFileSizeBytes = maxFileSizeBytes;
    }

    public long MaxFileSizeBytes { get; }

    /// <summary>
    /// Нужно ли начать новый файл перед записью строки. Пустой файл не ротируется никогда:
    /// иначе строка больше лимита зацикливала бы ротацию.
    /// </summary>
    public bool ShouldRotate(long currentSizeBytes, long incomingBytes) =>
        currentSizeBytes > 0 && currentSizeBytes + incomingBytes > MaxFileSizeBytes;

    /// <summary>
    /// Имя следующего файла: out.log → out.1.log → out.2.log.
    /// </summary>
    public static string RotatedPath(string basePath, int index)
    {
        if (index <= 0)
        {
            return basePath;
        }

        string? directory = Path.GetDirectoryName(basePath);
        string name = Path.GetFileNameWithoutExtension(basePath);
        string extension = Path.GetExtension(basePath);
        string rotated = $"{name}.{index}{extension}";
        return string.IsNullOrEmpty(directory) ? rotated : Path.Combine(directory, rotated);
    }
}
