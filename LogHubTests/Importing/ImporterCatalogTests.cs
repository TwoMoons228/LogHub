using LogHub.Configuration;
using LogHub.Importing;

namespace LogHubTests.Importing;

[TestFixture]
public class ImporterCatalogTests
{
    private static ImporterCatalog Catalog() => ImporterCatalog.FromAssembly(typeof(LogHubConfig).Assembly);

    [Test]
    public void KeyFor_StripsImporterSuffix_AndLowercases()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ImporterCatalog.KeyFor("PlainTextLogImporter"), Is.EqualTo("plaintext"));
            Assert.That(ImporterCatalog.KeyFor("CsvLogImporter"), Is.EqualTo("csv"));
        });
    }

    [Test]
    public void FromAssembly_FindsFileBasedImportersOnly()
    {
        Assert.That(Catalog().AvailableNames, Is.EquivalentTo(new[] { "plaintext", "csv" }));
    }

    [Test]
    public void Create_KnownName_ReturnsExpectedImporter()
    {
        ILogImporter importer = Catalog().Create("csv", new LogHubConfig());

        Assert.That(importer, Is.InstanceOf<CsvLogImporter>());
    }

    [Test]
    public void Create_UnknownName_ThrowsWithAvailableNames()
    {
        ArgumentException? error = Assert.Throws<ArgumentException>(
            () => Catalog().Create("syslog", new LogHubConfig()));

        Assert.That(error!.Message, Does.Contain("syslog").And.Contain("csv"));
    }
}
