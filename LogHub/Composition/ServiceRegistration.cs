using LogHub.Configuration;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Parsing;
using LogHub.Pipeline;
using LogHub.Writing;
using Microsoft.Extensions.DependencyInjection;

namespace LogHub.Composition;

/// <summary>
/// Композиционный корень: единственное место, где создаются объекты и где известны
/// конкретные реализации. Профиль (console / file) выбирается по имени из конфигурации,
/// поэтому переключение профиля не требует перекомпиляции.
/// </summary>
public static class ServiceRegistration
{
    public static ServiceProvider Build(LogHubConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        SinkCatalog catalog = SinkCatalog.FromAssembly(typeof(LogHubConfig).Assembly);
        ImporterCatalog importers = ImporterCatalog.FromAssembly(typeof(LogHubConfig).Assembly);

        ServiceCollection services = new();
        services.AddSingleton(config);
        services.AddSingleton<IConfigService, ConfigService>();
        services.AddSingleton<ILogImporter>(_ => importers.Create(config.SourceName, config));
        services.AddSingleton<LogLineParser>();
        services.AddSingleton(_ => new LogLevelFilter(config.MinLevel));
        services.AddSingleton<LogEntryFormatter>();
        services.AddSingleton<ILogSink>(_ => catalog.Create(config.SinkName, config));
        services.AddSingleton<LogPipeline>();
        services.AddSingleton<LogHubApplication>();

        return services.BuildServiceProvider();
    }
}
