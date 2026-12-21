using Az21.Silksong.NeedolinSilkRefill.Effect;

namespace Az21.Silksong.NeedolinSilkRefill.Refill.Tests;

public sealed class SilkRefillCalculatorTests
{
    [Test]
    [Arguments(1, 1.0f)]
    [Arguments(2, 0.5f)]
    [Arguments(3, 1.0f / 3.0f)]
    [Arguments(4, 0.25f)]
    [Arguments(5, 0.2f)]
    public async Task ComputeIntervalSeconds_WithSpeedMultiplier_ScalesInversely(int multiplier, float expected)
    {
        float actual = SilkRefillCalculator.ComputeIntervalSeconds(multiplier);
        await Assert.That(actual).IsEqualTo(expected).Within(0.0001f);
    }

    [Test]
    public async Task ComputeIntervalSeconds_WithCompiledVariant_ReturnsPositiveInterval()
    {
        float interval = SilkRefillCalculator.ComputeIntervalSeconds(RefillVariantInfo.SpeedMultiplier);

        await Assert.That(interval).IsGreaterThan(0f);
    }

    [Test]
    [Arguments(SilkRefillCalculator.MinSpeedMultiplier - 1)]
    [Arguments(-1)]
    [Arguments(SilkRefillCalculator.MaxSpeedMultiplier + 1)]
    public async Task
        ComputeIntervalSeconds_WithOutOfRangeMultiplier_ThrowsArgumentOutOfRangeException(int multiplier) =>
        await Assert.That(() => SilkRefillCalculator.ComputeIntervalSeconds(multiplier))
            .Throws<ArgumentOutOfRangeException>();

    [Test]
    [Arguments(1, 0, 9, 1)]
    [Arguments(3, 8, 9, 1)]
    [Arguments(2, 9, 9, 0)]
    [Arguments(2, 10, 9, 0)]
    [Arguments(2, 0, -2, 0)]
    [Arguments(0, 0, 9, 0)]
    [Arguments(-1, 0, 9, 0)]
    public async Task ComputeGrantAmount_WithHeadroom_ClampsToMaxSilk(
        int requested,
        int currentSilk,
        int currentMax,
        int expected
    )
    {
        int actual = SilkRefillCalculator.ComputeGrantAmount(requested, currentSilk, currentMax);
        await Assert.That(actual).IsEqualTo(expected);
    }

    [Test]
    [Arguments(true, 0, 9, true)]
    [Arguments(true, 8, 9, true)]
    [Arguments(true, 9, 9, false)]
    [Arguments(true, 0, -1, false)]
    [Arguments(false, 0, 9, false)]
    public async Task ShouldShowSpoolRefill_WithActiveAndCapState_ReturnsExpectedResult(
        bool isPerforming,
        int currentSilk,
        int currentMax,
        bool expected
    )
    {
        bool actual = SilkRefillCalculator.ShouldShowSpoolRefill(isPerforming, currentSilk, currentMax);
        await Assert.That(actual).IsEqualTo(expected);
    }

    [Test]
    [Arguments(true, 9, 9)]
    [Arguments(true, 10, 9)]
    [Arguments(true, 0, 0)]
    public async Task ComputeGlowHideReason_WhenPerformingAtOrAboveCap_ReturnsReachedCap(
        bool isPerforming,
        int currentSilk,
        int currentMax
    )
    {
        GlowHideReason actual = SilkRefillCalculator.ComputeGlowHideReason(isPerforming, currentSilk, currentMax);
        await Assert.That(actual).IsEqualTo(GlowHideReason.ReachedCap);
    }

    [Test]
    [Arguments(true, 4, 9)]
    [Arguments(false, 9, 9)]
    public async Task ComputeGlowHideReason_WhenBelowCapOrStopped_ReturnsStopped(
        bool isPerforming,
        int currentSilk,
        int currentMax
    )
    {
        GlowHideReason actual = SilkRefillCalculator.ComputeGlowHideReason(isPerforming, currentSilk, currentMax);
        await Assert.That(actual).IsEqualTo(GlowHideReason.Stopped);
    }

    [Test]
    public async Task ComputeTick_WithPartialProgressAndOverflowDelta_ClampsAndClearsProgress()
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(0.5, 1.0f, 3, 7, 9);

        await Assert.That(tick).IsEqualTo(new(2, 0.0));
    }

    [Test]
    public async Task ComputeTick_WithNaNProgress_ResetsBeforeAccumulating()
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(double.NaN, 0.5f, 1, 0, 9);

        await Assert.That(tick).IsEqualTo(new(0, 0.5));
    }
}
