namespace LogHubTests;

/// <summary>
/// Проверка того, что тестовый проект подключён к решению и запускается в CI.
/// Существенные тесты конвейера появляются в ЛР 1 вместе с кодом обработки.
/// </summary>
[TestFixture]
public class ProjectSetupTests
{
    [Test]
    public void Solution_BuildsAndTestRunnerStarts()
    {
        Assert.That(typeof(ProjectSetupTests).Assembly.GetName().Name, Is.EqualTo("LogHubTests"));
    }
}
