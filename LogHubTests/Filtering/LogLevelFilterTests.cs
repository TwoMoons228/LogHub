using LogHub.Core;
using LogHub.Filtering;

namespace LogHubTests.Filtering;

[TestFixture]
public class LogLevelFilterTests
{
    [Test]
    public void Accepts_EntryBelowMinLevel_Rejected()
    {
        LogLevelFilter filter = new(LogLevel.Info);

        Assert.That(filter.Accepts(new LogEntry(DateTime.UnixEpoch, LogLevel.Debug, "профиль загружен")), Is.False);
    }

    [Test]
    public void Accepts_EntryOnMinLevelBoundary_Accepted()
    {
        LogLevelFilter filter = new(LogLevel.Warn);

        Assert.Multiple(() =>
        {
            Assert.That(filter.Accepts(new LogEntry(DateTime.UnixEpoch, LogLevel.Warn, "квота диска 91%")), Is.True);
            Assert.That(filter.Accepts(new LogEntry(DateTime.UnixEpoch, LogLevel.Critical, "отказ массива")), Is.True);
        });
    }
}
