using LogHub.Writing;

namespace LogHubTests.Writing;

[TestFixture]
public class SizeRotationPolicyTests
{
    [Test]
    public void ShouldRotate_FirstEntryOfLargeFile_FalseSoOversizedLineStillWritten()
    {
        SizeRotationPolicy policy = new(maxFileSizeBytes: 64);

        Assert.That(policy.ShouldRotate(currentSizeBytes: 0, incomingBytes: 100), Is.False);
    }

    [Test]
    public void ShouldRotate_ExceedingLimit_True()
    {
        SizeRotationPolicy policy = new(maxFileSizeBytes: 1024);

        Assert.Multiple(() =>
        {
            Assert.That(policy.ShouldRotate(currentSizeBytes: 1000, incomingBytes: 40), Is.True);
            Assert.That(policy.ShouldRotate(currentSizeBytes: 900, incomingBytes: 100), Is.False);
        });
    }

    [Test]
    public void RotatedPath_InsertsIndexBeforeExtension()
    {
        Assert.Multiple(() =>
        {
            Assert.That(SizeRotationPolicy.RotatedPath("data/out.log", 0), Is.EqualTo("data/out.log"));
            Assert.That(
                SizeRotationPolicy.RotatedPath("data/out.log", 2),
                Is.EqualTo(Path.Combine("data", "out.2.log")));
        });
    }

    [Test]
    public void Constructor_NonPositiveLimit_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = new SizeRotationPolicy(0));
    }
}
