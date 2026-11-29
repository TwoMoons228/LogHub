using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Pipeline;
using LogHub.Writing;
using Microsoft.Extensions.DependencyInjection;

namespace LogHubTests.Composition;

[TestFixture]
public class ServiceRegistrationTests
{
    private static ServiceProvider Build(string sinkName) => (ServiceProvider)ServiceRegistration.Build(
        new LogHubConfig { SinkName = sinkName });

    [Test]
    public void ProfileConsole_ResolvesConsoleSink()
    {
        using ServiceProvider provider = Build("console");

        Assert.That(provider.GetRequiredService<ILogSink>(), Is.InstanceOf<ConsoleLogSink>());
    }

    [Test]
    public void ProfileFile_ResolvesFileSink()
    {
        using ServiceProvider provider = Build("file");

        Assert.That(provider.GetRequiredService<ILogSink>(), Is.InstanceOf<FileLogSink>());
    }

    [Test]
    public void UnknownProfile_FailsWithReadableError()
    {
        Assert.Throws<ArgumentException>(() => Build("telegram").GetRequiredService<ILogSink>().Dispose());
    }

    [Test]
    public void Container_ResolvesApplicationWithAllDependencies()
    {
        using ServiceProvider provider = Build("console");

        LogHubApplication application = provider.GetRequiredService<LogHubApplication>();

        Assert.That(application, Is.Not.Null);
        Assert.That(provider.GetRequiredService<LogPipeline>(), Is.Not.Null);
    }
}
