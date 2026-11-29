using LogHub.Core;

namespace LogHub.Configuration;

/// <summary>
/// Настройки прогона. Значения по умолчанию совпадают с config.txt из репозитория.
/// </summary>
public sealed record LogHubConfig
{
    public string InputPath { get; init; } = "data/sample-1.log";

    public string SourceName { get; init; } = "plaintext";

    public LogLevel MinLevel { get; init; } = LogLevel.Info;

    public string SinkName { get; init; } = "console";

    public string OutputPath { get; init; } = "data/out.log";

    public long MaxFileSizeBytes { get; init; } = 256 * 1024;
}
