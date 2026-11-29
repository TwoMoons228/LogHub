using LogHub.Configuration;
using LogHub.Core;
using LogHub.Pipeline;

namespace LogHub.Composition;

/// <summary>
/// Точка входа приложения. Зависимости приходят через конструктор: ни одного new внутри,
/// ни одного обращения к контейнеру.
/// </summary>
public sealed class LogHubApplication
{
    private readonly LogPipeline _pipeline;
    private readonly IConfigService _configService;

    public LogHubApplication(LogPipeline pipeline, IConfigService configService)
    {
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
        _configService = configService ?? throw new ArgumentNullException(nameof(configService));
    }

    public ProcessingStats Run()
    {
        ProcessingStats stats = _pipeline.Run();
        _configService.SetValue("last.read", stats.Read.ToString());
        _configService.SetValue("last.written", stats.Written.ToString());
        _configService.SetValue("last.skipped", stats.Skipped.ToString());
        return stats;
    }
}
