using System.Text;
using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Core;
using LogHub.Graph;
using Microsoft.Extensions.DependencyInjection;

// Композиционный корень: единственное обращение к провайдеру — здесь.
Console.OutputEncoding = Encoding.UTF8;

if (args.Length > 0 && args[0] == "graph")
{
    PrintGraph();
    return;
}

string configPath = args.Length > 0 ? args[0] : "config.txt";
LogHubConfig config = ConfigLoader.Load(configPath);

// using у провайдера обязателен: он освобождает приёмник и дописывает буфер файла
using ServiceProvider provider = ServiceRegistration.Build(config);
LogHubApplication application = provider.GetRequiredService<LogHubApplication>();

ProcessingStats stats = application.Run();

Console.WriteLine($"Обработано: {stats.Read}, записано: {stats.Written}, пропущено: {stats.Skipped}");

static void PrintGraph()
{
    ServiceGraph graph = ServiceGraphDemo.BuildWithCycle();

    Console.WriteLine("Обход в глубину (ручной итератор): " + string.Join(" → ", graph.DepthFirst("Program")));
    Console.WriteLine("Обход в глубину (yield return):   " + string.Join(" → ", graph.DepthFirstYield("Program")));
    Console.WriteLine("Обход в ширину:                   " + string.Join(" → ", graph.BreadthFirst("Program")));

    IReadOnlyList<string> cycle = graph.FindCycle();
    Console.WriteLine(cycle.Count == 0
        ? "Циклов нет"
        : "Циклическая зависимость: " + string.Join(" → ", cycle));
}
