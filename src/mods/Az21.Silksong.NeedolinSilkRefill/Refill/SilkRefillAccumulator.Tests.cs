namespace Az21.Silksong.NeedolinSilkRefill.Refill.Tests;

public sealed class SilkRefillAccumulatorTests
{
    [Test]
    public async Task Advance_At1xSpeed_EmitsOneSilkPerSecond()
    {
        SilkRefillAccumulator accumulator = new(1);

        int first = accumulator.Advance(0.6f, 0, 9);
        int second = accumulator.Advance(0.4f, 0, 9);
        int third = accumulator.Advance(0.99f, 1, 9);
        int fourth = accumulator.Advance(0.02f, 1, 9);

        await Assert.That(first).IsEqualTo(0);
        await Assert.That(second).IsEqualTo(1);
        await Assert.That(third).IsEqualTo(0);
        await Assert.That(fourth).IsEqualTo(1);
    }

    [Test]
    [Arguments(1, 1)]
    [Arguments(2, 2)]
    [Arguments(3, 3)]
    [Arguments(4, 4)]
    [Arguments(5, 5)]
    public async Task Advance_AfterOneSecond_EmitsExpectedSilkForVariant(int multiplier, int expectedSilk)
    {
        SilkRefillAccumulator accumulator = new(multiplier);
        int total = 0;

        // 0.125f is exactly representable in IEEE-754 binary floating point (8 * 0.125f == 1.0).
        for (int i = 0; i < 8; i++) { total += accumulator.Advance(0.125f, total, 20); }

        await Assert.That(total).IsEqualTo(expectedSilk);
    }

    [Test]
    public async Task Advance_WithLargeFrameDelta_ClampsToMaxAndClearsProgress()
    {
        SilkRefillAccumulator accumulator = new(5);

        int granted = accumulator.Advance(2.0f, 4, 6);
        int afterSpending = accumulator.Advance(0.1f, 5, 6);

        await Assert.That(granted).IsEqualTo(2);
        await Assert.That(afterSpending).IsEqualTo(0);
    }

    [Test]
    public async Task Advance_WithHugeFiniteDeltaTime_ClampsWithoutOverflow()
    {
        SilkRefillAccumulator accumulator = new(5);

        int granted = accumulator.Advance(1e20f, 2, 7);

        await Assert.That(granted).IsEqualTo(5);
    }

    [Test]
    public async Task Advance_WhenAtCap_DoesNotBankProgress()
    {
        SilkRefillAccumulator accumulator = new(2);

        int whileFull = accumulator.Advance(5.0f, 9, 9);
        int rightAfterSpend = accumulator.Advance(0.4f, 8, 9);

        await Assert.That(whileFull).IsEqualTo(0);
        await Assert.That(rightAfterSpend).IsEqualTo(0);
    }

    [Test]
    public async Task Reset_WithPartialProgress_ClearsProgress()
    {
        SilkRefillAccumulator accumulator = new(1);

        _ = accumulator.Advance(0.9f, 0, 9);
        accumulator.Reset();
        int afterReset = accumulator.Advance(0.2f, 0, 9);

        await Assert.That(afterReset).IsEqualTo(0);
    }

    [Test]
    [Arguments(0.0f)]
    [Arguments(-0.5f)]
    [Arguments(float.NaN)]
    [Arguments(float.PositiveInfinity)]
    [Arguments(float.NegativeInfinity)]
    public async Task Advance_WithInvalidOrNonPositiveDeltaTime_ReturnsZeroAndDoesNotPoisonState(float deltaTime)
    {
        SilkRefillAccumulator accumulator = new(1);

        int invalid = accumulator.Advance(deltaTime, 0, 9);
        int valid = accumulator.Advance(1.0f, 0, 9);

        await Assert.That(invalid).IsEqualTo(0);
        await Assert.That(valid).IsEqualTo(1);
    }

    [Test]
    [Arguments(SilkRefillCalculator.MinSpeedMultiplier - 1)]
    [Arguments(-1)]
    [Arguments(SilkRefillCalculator.MaxSpeedMultiplier + 1)]
    public async Task Constructor_WithOutOfRangeMultiplier_ThrowsArgumentOutOfRangeException(int multiplier) =>
        await Assert.That(() => new SilkRefillAccumulator(multiplier)).Throws<ArgumentOutOfRangeException>();
}
