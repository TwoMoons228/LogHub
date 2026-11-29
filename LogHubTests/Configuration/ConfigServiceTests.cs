using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Writing;
using Microsoft.Extensions.DependencyInjection;

namespace LogHubTests.Configuration;

[TestFixture]
public class ConfigServiceTests
{
    [Test]
    public void ConfigService_MissingKey_ReturnsNull()
    {
        IConfigService service = new ConfigService();

        Assert.That(service.GetValue("sink"), Is.Null);
    }

    [Test]
    public void ConfigService_SetValue_OverwritesPreviousValue()
    {
        IConfigService service = new ConfigService();

        service.SetValue("minLevel", "INFO");
        service.SetValue("minLevel", "WARN");

        Assert.That(service.GetValue("minLevel"), Is.EqualTo("WARN"));
    }

    [Test]
    public void ConfigService_TwoInstances_DoNotShareState()
    {
        IConfigService first = new ConfigService();
        IConfigService second = new ConfigService();

        first.SetValue("theme", "dark");

        Assert.Multiple(() =>
        {
            Assert.That(first.GetValue("theme"), Is.EqualTo("dark"));
            Assert.That(second.GetValue("theme"), Is.Null);
        });
    }

    [Test]
    public void ClassicSingleton_A_SetsValue_StateSurvivesAcrossTests()
    {
        ClassicConfigService.Instance.SetValue("theme", "dark");

        Assert.That(ClassicConfigService.Instance.GetValue("theme"), Is.EqualTo("dark"));
    }

    [Test]
    [Ignore("Демонстрация проблемы порядка: тест проходит только в наборе, потому что " +
            "ClassicSingleton_A_SetsValue_StateSurvivesAcrossTests оставляет в статическом хранилище theme=dark. " +
            "В одиночку (dotnet test --filter FullyQualifiedName~ClassicSingleton_B_ReadsValueLeftByPreviousTest) падает: " +
            "состояние живёт дольше теста. Для контейнера такой тест написать невозможно — у каждого провайдера своё состояние.")]
    public void ClassicSingleton_B_ReadsValueLeftByPreviousTest()
    {
        Assert.That(ClassicConfigService.Instance.GetValue("theme"), Is.EqualTo("dark"));
    }

    [Test]
    public void LazySingleton_ReturnsSameInstanceWithoutManualLock()
    {
        LazyConfigService.Instance.SetValue("owner", "loghub");

        Assert.Multiple(() =>
        {
            Assert.That(LazyConfigService.Instance.GetValue("owner"), Is.EqualTo("loghub"));
            Assert.That(ReferenceEquals(LazyConfigService.Instance, LazyConfigService.Instance), Is.True);
        });
    }

    [Test]
    public void Container_EachProviderHasItsOwnState()
    {
        static ServiceProvider Build() => new ServiceCollection()
            .AddSingleton<IConfigService, ConfigService>()
            .BuildServiceProvider();

        using ServiceProvider first = Build();
        using ServiceProvider second = Build();

        first.GetRequiredService<IConfigService>().SetValue("theme", "dark");

        Assert.Multiple(() =>
        {
            Assert.That(first.GetRequiredService<IConfigService>().GetValue("theme"), Is.EqualTo("dark"));
            Assert.That(second.GetRequiredService<IConfigService>().GetValue("theme"), Is.Null);
        });
    }

    [Test]
    public void Container_SingletonLifetime_ReturnsSameInstanceWithinProvider()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddSingleton<IConfigService, ConfigService>()
            .BuildServiceProvider();

        IConfigService first = provider.GetRequiredService<IConfigService>();
        IConfigService second = provider.GetRequiredService<IConfigService>();

        Assert.That(ReferenceEquals(first, second), Is.True);
    }
}
