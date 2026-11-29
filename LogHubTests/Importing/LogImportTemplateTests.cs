using LogHub.Core;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Parsing;
using LogHub.Pipeline;
using LogHubTests.TestDoubles;

namespace LogHubTests.Importing;

[TestFixture]
public class LogImportTemplateTests
{
    private sealed class RecordingImporter : LogImportTemplate
    {
        private readonly string[] _lines;
        private readonly bool _throwOnParse;

        public RecordingImporter(bool throwOnParse = false, params string[] lines)
        {
            _throwOnParse = throwOnParse;
            _lines = lines;
        }

        public List<string> Calls { get; } = new();

        protected override void Open() => Calls.Add("open");

        protected override IEnumerable<string> ReadRaw()
        {
            Calls.Add("read");
            return _lines;
        }

        protected override string? ParseRaw(string raw) =>
            _throwOnParse ? throw new FormatException("битая строка") : raw;

        protected override void Close() => Calls.Add("close");
    }

    /// <summary>Импортёр с переопределённым хуком: отсекает строки короче трёх символов.</summary>
    private sealed class StrictImporter : LogImportTemplate
    {
        private readonly string[] _lines;

        public StrictImporter(params string[] lines) => _lines = lines;

        protected override void Open()
        {
        }

        protected override IEnumerable<string> ReadRaw() => _lines;

        protected override string? ParseRaw(string raw) => raw;

        protected override bool IsValid(string rawLine) => rawLine.Length >= 3;

        protected override void Close()
        {
        }
    }

    [Test]
    public void Import_CallsTemplateStepsInOrder()
    {
        RecordingImporter importer = new(false, "первая", "вторая");

        importer.Import();

        Assert.Multiple(() =>
        {
            Assert.That(importer.Calls[0], Is.EqualTo("open"));
            Assert.That(importer.Calls[1], Is.EqualTo("read"));
            Assert.That(importer.Calls[^1], Is.EqualTo("close"));
        });
    }

    [Test]
    public void Import_DefaultHook_AcceptsAnyNonEmptyLine()
    {
        InMemoryLogImporter importer = new("строка", "", "   ", "ещё строка");

        ImportResult result = importer.Import();

        Assert.Multiple(() =>
        {
            Assert.That(result.Lines, Is.EqualTo(new[] { "строка", "ещё строка" }));
            Assert.That(result.Rejected, Is.EqualTo(2));
        });
    }

    [Test]
    public void Import_OverriddenHook_CutsRecordsOthersWouldKeep()
    {
        StrictImporter importer = new("okay", "ab", "годная");

        ImportResult result = importer.Import();

        Assert.Multiple(() =>
        {
            Assert.That(result.Lines, Is.EqualTo(new[] { "okay", "годная" }));
            Assert.That(result.Rejected, Is.EqualTo(1));
        });
    }

    [Test]
    public void Import_ParseFailure_CountedAsRejected()
    {
        InMemoryLogImporter importer = new(new[] { "[2026-01-01 00:00:00] INFO ok" });

        Assert.That(importer.Import().Lines, Has.Count.EqualTo(1));
    }

    [Test]
    public void Import_ParseThrows_ClosesSourceAnyway()
    {
        RecordingImporter importer = new(true, "строка");

        Assert.Throws<FormatException>(() => importer.Import());
        Assert.That(importer.Calls[^1], Is.EqualTo("close"));
    }

    [Test]
    public void SwappingStrategy_ChangesPipelineResult()
    {
        // одна и та же настройка конвейера, разные импортёры: подмена стратегии меняет результат
        RecordingSink fromCsv = new();
        RecordingSink fromMemory = new();

        LogPipeline csvPipeline = new(
            new CsvLogImporter(new StringReader("timestamp;level;message\n2026-11-29 22:00:01;INFO;Строка из CSV\n")),
            new LogLineParser(),
            new LogLevelFilter(LogLevel.Info),
            new LogEntryFormatter(),
            new[] { fromCsv });

        LogPipeline memoryPipeline = new(
            new InMemoryLogImporter("[2026-11-29 22:00:02] INFO Строка из памяти"),
            new LogLineParser(),
            new LogLevelFilter(LogLevel.Info),
            new LogEntryFormatter(),
            new[] { fromMemory });

        csvPipeline.Run();
        memoryPipeline.Run();

        Assert.Multiple(() =>
        {
            Assert.That(fromCsv.Lines, Has.Count.EqualTo(1));
            Assert.That(fromMemory.Lines, Has.Count.EqualTo(1));
            Assert.That(fromCsv.Lines[0], Is.Not.EqualTo(fromMemory.Lines[0]));
            Assert.That(fromCsv.Lines[0], Does.Contain("из CSV"));
        });
    }
}
