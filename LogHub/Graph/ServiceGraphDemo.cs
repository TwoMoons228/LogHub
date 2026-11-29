namespace LogHub.Graph;

/// <summary>
/// Граф зависимостей самого LogHub: то, что реально собирается в композиционном корне.
/// Отдельный метод с циклом — конфигурация с ошибкой: такой граф тоже обязан обходиться без зацикливания.
/// </summary>
public static class ServiceGraphDemo
{
    public static ServiceGraph Build()
    {
        ServiceGraph graph = new();
        graph.AddService("Program", "LogHubApplication", "ServiceRegistration", "ConfigLoader");
        graph.AddService("ServiceRegistration", "SinkCatalog", "ImporterCatalog", "LogPipeline");
        graph.AddService("LogHubApplication", "LogPipeline", "ConfigService");
        graph.AddService("LogPipeline", "PlainTextLogImporter", "LogLineParser", "LogLevelFilter",
            "LogEntryFormatter", "ConsoleLogSink");
        graph.AddService("LogPipeline", "FileLogSink");
        graph.AddService("ImporterCatalog", "PlainTextLogImporter", "CsvLogImporter");
        graph.AddService("SinkCatalog", "ConsoleLogSink", "FileLogSink");
        graph.AddService("FileLogSink", "SizeRotationPolicy");
        graph.AddService("LogLineParser", "LogLevelTokens");
        graph.AddService("LogLevelFilter", "LogLevelTokens");
        graph.AddService("ConsoleLogSink", "LogHubConfig");
        graph.AddService("FileLogSink", "LogHubConfig");
        graph.AddService("PlainTextLogImporter", "LogHubConfig");
        graph.AddService("CsvLogImporter", "LogHubConfig");
        return graph;
    }

    /// <summary>
    /// Тот же граф плюс ошибка конфигурации: политике ротации понадобился приёмник,
    /// а приёмнику — политика. Цикл находится и печатается, обход не зацикливается.
    /// </summary>
    public static ServiceGraph BuildWithCycle()
    {
        ServiceGraph graph = Build();
        graph.AddService("SizeRotationPolicy", "FileLogSink");
        return graph;
    }
}
