using System.Text;
using LogHub.Configuration;

namespace LogHub.Writing;

/// <summary>
/// Запись в файл с ротацией по размеру (особое требование варианта 1).
/// Файл открывается при первой записи: приёмник, который ничего не получил, не создаёт пустой файл.
/// </summary>
public sealed class FileLogSink : ILogSink
{
    private readonly string _basePath;
    private readonly SizeRotationPolicy _rotation;
    private StreamWriter? _writer;
    private long _currentSizeBytes;
    private int _rotationIndex;

    public FileLogSink(LogHubConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        _basePath = config.OutputPath;
        _rotation = new SizeRotationPolicy(config.MaxFileSizeBytes);
    }

    public void Write(string formattedEntry)
    {
        ArgumentNullException.ThrowIfNull(formattedEntry);

        long incomingBytes = Encoding.UTF8.GetByteCount(formattedEntry) + Encoding.UTF8.GetByteCount(Environment.NewLine);

        if (_writer is null)
        {
            _writer = OpenWriter(SizeRotationPolicy.RotatedPath(_basePath, _rotationIndex));
            _currentSizeBytes = 0;
        }
        else if (_rotation.ShouldRotate(_currentSizeBytes, incomingBytes))
        {
            _writer.Dispose();
            _rotationIndex++;
            _writer = OpenWriter(SizeRotationPolicy.RotatedPath(_basePath, _rotationIndex));
            _currentSizeBytes = 0;
        }

        _writer.WriteLine(formattedEntry);
        _currentSizeBytes += incomingBytes;
    }

    public void Dispose()
    {
        _writer?.Dispose();
        _writer = null;
    }

    private static StreamWriter OpenWriter(string path) => new(path, append: false, Encoding.UTF8);
}
