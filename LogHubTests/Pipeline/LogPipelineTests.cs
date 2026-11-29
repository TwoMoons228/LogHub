using LogHub.Core;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Parsing;
using LogHub.Pipeline;
using LogHubTests.TestDoubles;

namespace LogHubTests.Pipeline;

[TestFixture]
public class LogPipelineTests
{
    // Строки взяты из data/sample-1.log: две корректные записи, пять неразбираемых,
    // одна DEBUG, которая отсекается фильтром при minLevel = INFO.
    private static readonly string[] SampleLines =
    {
        "[2026-11-29 21:14:03] INFO Сервер запущен, версия 1.4.2",
        "[2026-11-29 21:14:05] DEBUG Пул соединений инициализирован, размер 10",
        "2026-11-29 21:14:15] INFO Лишняя закрывающая скобка в начале записи",
        "[2026-11-29 21:14:24] TRACE Уровень, которого нет в спецификации формата",
        "[2026-11-29 21:15:00] CRITICAL Отказ дискового массива RAID-5, деградация",
        string.Empty,
        "[2026-11-29 21:15:22]INFO Нет пробела после закрывающей скобки",
        "[29.11.2026 21:15:25] ERROR Дата в формате dd.MM.yyyy не поддерживается",
    };

    private static LogPipeline CreatePipeline(LogLevel minLevel, params RecordingSink[] sinks) => new(
        new InMemoryLogImporter(SampleLines),
        new LogLineParser(),
        new LogLevelFilter(minLevel),
        new LogEntryFormatter(),
        sinks);

    [Test]
    public void Run_SampleInput_ProducesSameOutputAsOriginalGodObject()
    {
        // Эталон снят с запуска исходного LogProcessingModule на том же наборе строк.
        string[] expected =
        {
            "2026-11-29 21:14:03 [INFO] Сервер запущен, версия 1.4.2",
            "2026-11-29 21:15:00 [CRITICAL] Отказ дискового массива RAID-5, деградация",
        };
        RecordingSink sink = new();

        CreatePipeline(LogLevel.Info, sink).Run();

        Assert.That(sink.Lines, Is.EqualTo(expected));
    }

    [Test]
    public void Run_SampleInput_CountersMatchOriginalGodObject()
    {
        RecordingSink sink = new();

        ProcessingStats stats = CreatePipeline(LogLevel.Info, sink).Run();

        Assert.Multiple(() =>
        {
            Assert.That(stats.Read, Is.EqualTo(8), "прочитано строк");
            Assert.That(stats.Written, Is.EqualTo(2), "записано записей");
            Assert.That(stats.Skipped, Is.EqualTo(6), "пропущено: 5 ошибок разбора + 1 отфильтрованная DEBUG");
        });
    }

    [Test]
    public void Run_TwoSinks_BothReceiveIdenticalLines()
    {
        RecordingSink first = new();
        RecordingSink second = new();

        CreatePipeline(LogLevel.Info, first, second).Run();

        Assert.That(second.Lines, Is.EqualTo(first.Lines));
        Assert.That(first.Lines, Has.Count.EqualTo(2));
    }

    [Test]
    public void Run_MinLevelCritical_WritesOnlyCriticalEntries()
    {
        RecordingSink sink = new();

        ProcessingStats stats = CreatePipeline(LogLevel.Critical, sink).Run();

        Assert.Multiple(() =>
        {
            Assert.That(sink.Lines, Has.Count.EqualTo(1));
            Assert.That(stats.Written, Is.EqualTo(1));
            Assert.That(stats.Skipped, Is.EqualTo(7));
        });
    }

    [Test]
    public void Run_EmptyInput_ReturnsZeroCounters()
    {
        RecordingSink sink = new();
        LogPipeline pipeline = new(
            new InMemoryLogImporter(),
            new LogLineParser(),
            new LogLevelFilter(LogLevel.Info),
            new LogEntryFormatter(),
            new[] { sink });

        ProcessingStats stats = pipeline.Run();

        Assert.Multiple(() =>
        {
            Assert.That(stats, Is.EqualTo(new ProcessingStats(0, 0, 0)));
            Assert.That(sink.Lines, Is.Empty);
        });
    }

    [Test]
    public void Run_HookRejectedLines_CountedAsReadAndSkipped()
    {
        RecordingSink sink = new();
        LogPipeline pipeline = new(
            new InMemoryLogImporter("[2026-11-29 21:14:03] INFO Одна годная строка", "   "),
            new LogLineParser(),
            new LogLevelFilter(LogLevel.Info),
            new LogEntryFormatter(),
            new[] { sink });

        ProcessingStats stats = pipeline.Run();

        Assert.Multiple(() =>
        {
            Assert.That(stats.Read, Is.EqualTo(2));
            Assert.That(stats.Written, Is.EqualTo(1));
            Assert.That(stats.Skipped, Is.EqualTo(1));
        });
    }
}
