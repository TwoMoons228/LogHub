using LogHub.Core;
using LogHub.Parsing;

namespace LogHubTests.Parsing;

[TestFixture]
public class LogLineParserTests
{
    private readonly LogLineParser _parser = new();

    [Test]
    public void TryParse_ValidLine_ReturnsAllFields()
    {
        bool parsed = _parser.TryParse("[2026-11-29 21:14:03] INFO Сервер запущен, версия 1.4.2", out LogEntry entry);

        Assert.That(parsed, Is.True);
        Assert.Multiple(() =>
        {
            Assert.That(entry.Timestamp, Is.EqualTo(new DateTime(2026, 11, 29, 21, 14, 3)));
            Assert.That(entry.Level, Is.EqualTo(LogLevel.Info));
            Assert.That(entry.Message, Is.EqualTo("Сервер запущен, версия 1.4.2"));
        });
    }

    [Test]
    public void TryParse_LevelIsCaseSensitive_RejectsLowercaseToken()
    {
        bool parsed = _parser.TryParse("[2026-11-29 21:15:03] info Сообщение в нижнем регистре", out _);

        Assert.That(parsed, Is.False);
    }

    [Test]
    public void TryParse_UnknownLevel_Rejected()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_parser.TryParse("[2026-11-29 21:14:24] TRACE Такого уровня нет в спецификации", out _), Is.False);
            Assert.That(_parser.TryParse("[2026-11-29 21:16:10] WARNING Слово WARNING вместо WARN", out _), Is.False);
        });
    }

    [Test]
    public void TryParse_DateInAnotherFormat_Rejected()
    {
        bool parsed = _parser.TryParse("[29.11.2026 21:15:25] ERROR Дата в формате dd.MM.yyyy", out _);

        Assert.That(parsed, Is.False);
    }

    [Test]
    public void TryParse_LineWithoutOpeningBracket_Rejected()
    {
        bool parsed = _parser.TryParse("2026-11-29 21:14:15] INFO Лишняя закрывающая скобка", out _);

        Assert.That(parsed, Is.False);
    }

    [Test]
    public void TryParse_EmptyAndBlankLines_Rejected()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_parser.TryParse(string.Empty, out _), Is.False);
            Assert.That(_parser.TryParse("   ", out _), Is.False);
            Assert.That(_parser.TryParse("[2026-11-29 21:15:31] ERROR", out _), Is.False);
        });
    }

    [Test]
    public void TryParse_MessageWithBracketsAndSpaces_KeptAsIs()
    {
        bool parsed = _parser.TryParse(
            "[2026-11-29 21:15:35] INFO Архив проверен  [part 1/2]  повреждений нет",
            out LogEntry entry);

        Assert.That(parsed, Is.True);
        Assert.That(entry.Message, Is.EqualTo("Архив проверен  [part 1/2]  повреждений нет"));
    }
}
