using System.Text;
using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Core;
using Microsoft.Extensions.DependencyInjection;

// Композиционный корень: единственное обращение к провайдеру — здесь.
Console.OutputEncoding = Encoding.UTF8;

string configPath = args.Length > 0 ? args[0] : "config.txt";
LogHubConfig config = ConfigLoader.Load(configPath);

// using у провайдера обязателен: он освобождает приёмник и дописывает буфер файла
using ServiceProvider provider = ServiceRegistration.Build(config);
LogHubApplication application = provider.GetRequiredService<LogHubApplication>();

ProcessingStats stats = application.Run();

Console.WriteLine($"Обработано: {stats.Read}, записано: {stats.Written}, пропущено: {stats.Skipped}");
