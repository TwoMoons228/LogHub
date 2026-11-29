using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Writing;

namespace LogHubTests.Composition;

[TestFixture]
public class SinkCatalogTests
{
    private static SinkCatalog CatalogUnderTest() => SinkCatalog.FromAssembly(typeof(LogHubConfig).Assembly);

    [Test]
    public void KeyFor_StripsLogSinkSuffix_AndLowercases()
    {
        Assert.Multiple(() =>
        {
            Assert.That(SinkCatalog.KeyFor("ConsoleLogSink"), Is.EqualTo("console"));
            Assert.That(SinkCatalog.KeyFor("FileLogSink"), Is.EqualTo("file"));
        });
    }

    [Test]
    public void FromAssembly_FindsBuiltInSinks()
    {
        SinkCatalog catalog = CatalogUnderTest();

        Assert.That(catalog.AvailableNames, Is.EquivalentTo(new[] { "console", "file" }));
    }

    [Test]
    public void Create_KnownName_ReturnsSinkOfExpectedType()
    {
        ILogSink sink = CatalogUnderTest().Create("console", new LogHubConfig());

        Assert.That(sink, Is.InstanceOf<ConsoleLogSink>());
        sink.Dispose();
    }

    [Test]
    public void Create_UnknownName_ThrowsWithAvailableNamesInMessage()
    {
        ArgumentException? error = Assert.Throws<ArgumentException>(
            () => CatalogUnderTest().Create("telegram", new LogHubConfig()));

        Assert.That(error!.Message, Does.Contain("telegram").And.Contain("console"));
    }
}
