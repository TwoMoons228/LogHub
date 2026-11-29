using LogHub.Importing;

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
}
