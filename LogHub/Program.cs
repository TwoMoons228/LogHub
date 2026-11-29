using System.Text;
using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Core;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Pipeline;
using LogHub.Reading;
using LogHub.Writing;

// Композиционный корень: единственное место, где объекты создаются через new
// и где по конфигурации выбирается реализация приёмника.
Console.OutputEncoding = Encoding.UTF8;

string configPath = args.Length > 0 ? args[0] : "config.txt";
LogHubConfig config = ConfigLoader.Load(configPath);

ILogReader reader = new FileLogReader(config.InputPath);
SinkCatalog catalog = SinkCatalog.FromAssembly(typeof(LogHubConfig).Assembly);
using ILogSink sink = catalog.Create(config.SinkName, config);

LogPipeline pipeline = new(
    reader,
    new LogLineParser(),
    new LogLevelFilter(config.MinLevel),
    new LogEntryFormatter(),
    new[] { sink });

ProcessingStats stats = pipeline.Run();

Console.WriteLine($"Обработано: {stats.Read}, записано: {stats.Written}, пропущено: {stats.Skipped}");
