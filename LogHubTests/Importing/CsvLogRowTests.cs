using LogHub.Importing;

namespace LogHubTests.Importing;

[TestFixture]
public class CsvLogRowTests
{
    [Test]
    public void IsValid_ThreeFields_True()
    {
        Assert.That(CsvLogRow.IsValid("2026-11-29 22:00:01;INFO;Сервис запущен"), Is.True);
    }

    [Test]
    public void IsValid_TwoFieldsOrExtraSeparator_False()
    {
        Assert.Multiple(() =>
        {
            Assert.That(CsvLogRow.IsValid("2026-11-29 22:00:06;INFO"), Is.False);
            Assert.That(CsvLogRow.IsValid("2026-11-29 22:00:08;INFO;Запись; с точкой с запятой"), Is.False);
            Assert.That(CsvLogRow.IsValid("   "), Is.False);
        });
    }

    [Test]
    public void ToCanonical_ValidRow_ProducesVariantOneLine()
    {
        string? canonical = CsvLogRow.ToCanonical("2026-11-29 22:00:03; warn ;Квота диска 88%");

        Assert.That(canonical, Is.EqualTo("[2026-11-29 22:00:03] WARN Квота диска 88%"));
    }

    [Test]
    public void ToCanonical_EmptyMessage_ReturnsNull()
    {
        Assert.Multiple(() =>
        {
            Assert.That(CsvLogRow.ToCanonical("2026-11-29 22:00:06;INFO;"), Is.Null);
            Assert.That(CsvLogRow.ToCanonical("2026-11-29 22:00:06;INFO"), Is.Null);
        });
    }
}
