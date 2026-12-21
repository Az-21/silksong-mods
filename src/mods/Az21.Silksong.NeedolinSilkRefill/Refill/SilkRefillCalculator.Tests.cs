namespace Az21.Silksong.NeedolinSilkRefill.Refill.Tests;

public sealed class SilkRefillCalculatorTests
{
    [Test]
    [Arguments("0", 0.0)]
    [Arguments("0.0", 0.0)]
    [Arguments("-0.0", 0.0)]
    [Arguments("0.0625", 0.0625)]
    [Arguments("0.26", 0.26)]
    [Arguments(" 0.5 ", 0.5)]
    [Arguments("1", 1.0)]
    [Arguments("5.0", 5.0)]
    public async Task ParseInterval_WithValidConfigString_ReturnsParsedInterval(
        string rawValue,
        double expectedInterval
    )
    {
        RefillIntervalResolution actual = SilkRefillCalculator.ParseInterval(rawValue);

        await Assert.That(actual).IsEqualTo(new(expectedInterval, RefillIntervalAdjustment.None));
    }

    [Test]
    [Arguments("-0.001")]
    [Arguments("-1.5")]
    public async Task ParseInterval_WhenNegative_ClampsToDisabled(string rawValue)
    {
        RefillIntervalResolution actual = SilkRefillCalculator.ParseInterval(rawValue);

        await Assert.That(actual)
            .IsEqualTo(new(SilkRefillCalculator.DisabledIntervalSeconds, RefillIntervalAdjustment.ClampedToDisabled));
    }

    [Test]
    [Arguments("0.001")]
    [Arguments("0.05")]
    [Arguments("0.0624")]
    public async Task ParseInterval_BelowMinActive_ClampsToMinActive(string rawValue)
    {
        RefillIntervalResolution actual = SilkRefillCalculator.ParseInterval(rawValue);

        await Assert.That(actual)
            .IsEqualTo(new(SilkRefillCalculator.MinActiveIntervalSeconds, RefillIntervalAdjustment.ClampedToMinActive));
    }

    [Test]
    [Arguments("5.001")]
    [Arguments("10.0")]
    public async Task ParseInterval_AboveMaximum_ClampsToMax(string rawValue)
    {
        RefillIntervalResolution actual = SilkRefillCalculator.ParseInterval(rawValue);

        await Assert.That(actual)
            .IsEqualTo(new(SilkRefillCalculator.MaxIntervalSeconds, RefillIntervalAdjustment.ClampedToMax));
    }

    [Test]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("abc")]
    [Arguments("NaN")]
    [Arguments("Infinity")]
    [Arguments("-Infinity")]
    public async Task ParseInterval_WithInvalidConfigString_DefaultsToVanillaInterval(string rawValue)
    {
        RefillIntervalResolution actual = SilkRefillCalculator.ParseInterval(rawValue);

        await Assert.That(actual)
            .IsEqualTo(new(SilkRefillCalculator.DefaultIntervalSeconds, RefillIntervalAdjustment.DefaultedInvalid));
    }

    [Test]
    public async Task ParseInterval_WithNull_DefaultsToVanillaInterval()
    {
        RefillIntervalResolution actual = SilkRefillCalculator.ParseInterval(null);

        await Assert.That(actual)
            .IsEqualTo(new(SilkRefillCalculator.DefaultIntervalSeconds, RefillIntervalAdjustment.DefaultedInvalid));
    }

    [Test]
    [Arguments(0.0, "0.0")]
    [Arguments(0.0625, "0.0625")]
    [Arguments(0.26, "0.26")]
    [Arguments(0.5, "0.5")]
    [Arguments(1.0, "1.0")]
    [Arguments(5.0, "5.0")]
    public async Task FormatSeconds_WithValidValue_IncludesDecimalPlace(double seconds, string expected)
    {
        string actual = SilkRefillCalculator.FormatSeconds(seconds);

        await Assert.That(actual).IsEqualTo(expected);
    }

    [Test]
    public async Task ResolveInterval_WithNegativeZero_NormalizesToPositiveZero()
    {
        RefillIntervalResolution actual = SilkRefillCalculator.ResolveInterval(-0.0);

        await Assert.That(actual.Adjustment).IsEqualTo(RefillIntervalAdjustment.None);
        await Assert.That(double.IsNegative(actual.IntervalSeconds)).IsFalse();
        await Assert.That(actual.IntervalSeconds).IsEqualTo(0.0);
    }

    [Test]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NegativeInfinity)]
    public async Task ResolveInterval_WithNonFiniteValue_DefaultsToVanillaInterval(double value)
    {
        RefillIntervalResolution actual = SilkRefillCalculator.ResolveInterval(value);

        await Assert.That(actual)
            .IsEqualTo(new(SilkRefillCalculator.DefaultIntervalSeconds, RefillIntervalAdjustment.DefaultedInvalid));
    }

    [Test]
    public async Task FormatAdjustmentWarning_WhenNoAdjustment_ReturnsNull()
    {
        string? actual = SilkRefillCalculator.FormatAdjustmentWarning(
            "SecondsPerSilkChunk",
            "0.26",
            new(0.26, RefillIntervalAdjustment.None)
        );

        await Assert.That(actual).IsNull();
    }

    [Test]
    public async Task FormatAdjustmentWarning_WhenClampedToDisabled_FormatsWarning()
    {
        string? actual = SilkRefillCalculator.FormatAdjustmentWarning(
            "SecondsPerSilkChunk",
            "-1.0",
            new(SilkRefillCalculator.DisabledIntervalSeconds, RefillIntervalAdjustment.ClampedToDisabled)
        );

        await Assert.That(actual)
            .IsEqualTo("Configured SecondsPerSilkChunk ('-1.0') is below 0.0; clamping to 0.0 (refill disabled).");
    }

    [Test]
    public async Task FormatAdjustmentWarning_WhenClampedToMinActive_FormatsWarning()
    {
        string? actual = SilkRefillCalculator.FormatAdjustmentWarning(
            "SecondsPerSilkChunk",
            "0.01",
            new(SilkRefillCalculator.MinActiveIntervalSeconds, RefillIntervalAdjustment.ClampedToMinActive)
        );

        await Assert.That(actual)
            .IsEqualTo(
                "Configured SecondsPerSilkChunk ('0.01') is below minimum active interval 0.0625; clamping to 0.0625."
            );
    }

    [Test]
    public async Task FormatAdjustmentWarning_WhenClampedToMax_FormatsWarning()
    {
        string? actual = SilkRefillCalculator.FormatAdjustmentWarning(
            "SecondsPerSilkChunk",
            "10.0",
            new(SilkRefillCalculator.MaxIntervalSeconds, RefillIntervalAdjustment.ClampedToMax)
        );

        await Assert.That(actual).IsEqualTo("Configured SecondsPerSilkChunk ('10.0') exceeds 5.0; clamping to 5.0.");
    }

    [Test]
    public async Task FormatAdjustmentWarning_WhenDefaultedInvalid_FormatsWarning()
    {
        string? actual = SilkRefillCalculator.FormatAdjustmentWarning(
            "SecondsPerSilkChunk",
            "abc",
            new(SilkRefillCalculator.DefaultIntervalSeconds, RefillIntervalAdjustment.DefaultedInvalid)
        );

        await Assert.That(actual).IsEqualTo("Configured SecondsPerSilkChunk ('abc') is invalid; defaulting to 0.26.");
    }

    [Test]
    public async Task FormatAdjustmentWarning_WithUnexpectedAdjustment_ThrowsArgumentOutOfRangeException() =>
        await Assert.That(() => SilkRefillCalculator.FormatAdjustmentWarning(
                    "SecondsPerSilkChunk",
                    "0.26",
                    new(0.26, (RefillIntervalAdjustment)99)
                )
            )
            .Throws<ArgumentOutOfRangeException>();

    [Test]
    [Arguments(0, 9, 0.26)]
    [Arguments(8, 9, 2.0)]
    public async Task ComputeVisualState_WithPositiveIntervalBelowCap_ReturnsRefilling(
        int currentSilk,
        int currentMax,
        double intervalSeconds
    )
    {
        RefillVisualState actual = SilkRefillCalculator.ComputeVisualState(currentSilk, currentMax, intervalSeconds);
        await Assert.That(actual).IsEqualTo(RefillVisualState.Refilling);
    }

    [Test]
    [Arguments(9, 9, 0.26)]
    [Arguments(10, 9, 2.0)]
    [Arguments(0, 0, 0.26)]
    [Arguments(0, -1, 0.26)]
    public async Task ComputeVisualState_WithPositiveIntervalAtOrAboveCap_ReturnsReachedCap(
        int currentSilk,
        int currentMax,
        double intervalSeconds
    )
    {
        RefillVisualState actual = SilkRefillCalculator.ComputeVisualState(currentSilk, currentMax, intervalSeconds);
        await Assert.That(actual).IsEqualTo(RefillVisualState.ReachedCap);
    }

    [Test]
    [Arguments(0, 9, 0.0)]
    [Arguments(0, 9, double.NaN)]
    [Arguments(9, 9, 0.0)]
    [Arguments(9, 9, double.NaN)]
    public async Task ComputeVisualState_WhenIntervalNotPositive_ReturnsStopped(
        int currentSilk,
        int currentMax,
        double intervalSeconds
    )
    {
        RefillVisualState actual = SilkRefillCalculator.ComputeVisualState(currentSilk, currentMax, intervalSeconds);
        await Assert.That(actual).IsEqualTo(RefillVisualState.Stopped);
    }

    [Test]
    public async Task ComputeTick_WithStartDelay_ConsumesDelayBeforeCountingElapsedTime()
    {
        SilkRefillTickResult waiting = SilkRefillCalculator.ComputeTick(new(0.0, 0.15), 0.1f, 0.26, 0, 9);
        SilkRefillTickResult crossesDelay = SilkRefillCalculator.ComputeTick(waiting.NextTimer, 0.1f, 0.26, 0, 9);

        await Assert.That(waiting.GrantedSilk).IsEqualTo(0);
        await Assert.That(waiting.NextTimer.ElapsedSeconds).IsEqualTo(0.0);
        await Assert.That(Math.Abs(waiting.NextTimer.StartDelaySeconds - 0.05)).IsLessThan(1e-6);
        await Assert.That(crossesDelay.GrantedSilk).IsEqualTo(0);
        await Assert.That(crossesDelay.NextTimer.StartDelaySeconds).IsEqualTo(0.0);
        await Assert.That(Math.Abs(crossesDelay.NextTimer.ElapsedSeconds - 0.05)).IsLessThan(1e-6);
    }

    [Test]
    public async Task ComputeTick_WithDisabledInterval_EmitsNothingAndResetsTimers()
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(new(0.2, 0.0), 10.0f, 0.0, 0, 9);

        await Assert.That(tick).IsEqualTo(new(0, RefillTimerState.Initial));
    }

    [Test]
    public async Task ComputeTick_AtTwoSecondInterval_EmitsOneSilkEveryTwoSeconds()
    {
        SilkRefillTickResult first = SilkRefillCalculator.ComputeTick(new(0.0, 0.0), 1.0f, 2.0, 0, 9);
        SilkRefillTickResult second = SilkRefillCalculator.ComputeTick(first.NextTimer, 1.0f, 2.0, 0, 9);
        SilkRefillTickResult third = SilkRefillCalculator.ComputeTick(second.NextTimer, 1.0f, 2.0, 1, 9);
        SilkRefillTickResult fourth = SilkRefillCalculator.ComputeTick(third.NextTimer, 1.0f, 2.0, 1, 9);

        await Assert.That(first.GrantedSilk).IsEqualTo(0);
        await Assert.That(second.GrantedSilk).IsEqualTo(1);
        await Assert.That(third.GrantedSilk).IsEqualTo(0);
        await Assert.That(fourth.GrantedSilk).IsEqualTo(1);
    }

    [Test]
    public async Task ComputeTick_AtDefaultInterval_EmitsOneSilkAtPointTwoSixSeconds()
    {
        SilkRefillTickResult before = SilkRefillCalculator.ComputeTick(
            new(0.0, 0.0),
            0.25f,
            SilkRefillCalculator.DefaultIntervalSeconds,
            0,
            9
        );
        SilkRefillTickResult after = SilkRefillCalculator.ComputeTick(
            before.NextTimer,
            0.02f,
            SilkRefillCalculator.DefaultIntervalSeconds,
            0,
            9
        );

        await Assert.That(before.GrantedSilk).IsEqualTo(0);
        await Assert.That(after.GrantedSilk).IsEqualTo(1);
        await Assert.That(Math.Abs(after.NextTimer.ElapsedSeconds - 0.01)).IsLessThan(1e-6);
    }

    [Test]
    [Arguments(0.0, 0)]
    [Arguments(2.0, 0)]
    [Arguments(1.0, 1)]
    [Arguments(0.5, 2)]
    [Arguments(0.25, 4)]
    [Arguments(0.0625, 16)]
    public async Task ComputeTick_AfterOneSecond_EmitsExpectedSilkForInterval(double intervalSeconds, int expectedSilk)
    {
        RefillTimerState timer = new(0.0, 0.0);
        int total = 0;

        // 0.125f is exactly representable in IEEE-754 binary floating point (8 * 0.125f == 1.0).
        for (int i = 0; i < 8; i++)
        {
            SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(timer, 0.125f, intervalSeconds, total, 40);
            timer = tick.NextTimer;
            total += tick.GrantedSilk;
        }

        await Assert.That(total).IsEqualTo(expectedSilk);
    }

    [Test]
    public async Task ComputeTick_WithPartialElapsedAndOverflowDelta_ClampsAndResetsTimers()
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(new(0.2, 0.0), 1.0f, 0.5, 7, 9);

        await Assert.That(tick).IsEqualTo(new(2, RefillTimerState.Initial));
    }

    [Test]
    public async Task ComputeTick_WithHugeFiniteDeltaTime_ClampsWithoutOverflow()
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(
            new(0.0, 0.0),
            1e20f,
            SilkRefillCalculator.MinActiveIntervalSeconds,
            2,
            7
        );

        await Assert.That(tick).IsEqualTo(new(5, RefillTimerState.Initial));
    }

    [Test]
    public async Task ComputeTick_WhenAtCap_DoesNotBankElapsedTime()
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(new(0.2, 0.0), 5.0f, 0.26, 9, 9);

        await Assert.That(tick).IsEqualTo(new(0, RefillTimerState.Initial));
    }

    [Test]
    [Arguments(0.0f)]
    [Arguments(-0.5f)]
    [Arguments(float.NaN)]
    [Arguments(float.PositiveInfinity)]
    [Arguments(float.NegativeInfinity)]
    public async Task ComputeTick_WithInvalidOrNonPositiveDeltaTime_ReturnsZeroAndPreservesState(float deltaTime)
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(new(0.1, 0.05), deltaTime, 0.26, 0, 9);

        await Assert.That(tick).IsEqualTo(new(0, new(0.1, 0.05)));
    }

    [Test]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NegativeInfinity)]
    [Arguments(-0.5)]
    public async Task ComputeTick_WithInvalidTimerAndDeltaTime_SanitizesBothTimerFields(double invalidValue)
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(new(invalidValue, invalidValue), 0.0f, 0.26, 0, 9);

        await Assert.That(tick).IsEqualTo(new(0, new(0.0, 0.0)));
    }

    [Test]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NegativeInfinity)]
    [Arguments(-0.5)]
    public async Task ComputeTick_WithInvalidElapsed_ResetsBeforeAccumulating(double previousElapsed)
    {
        // 0.125f is exactly representable in IEEE-754 binary floating point.
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(new(previousElapsed, 0.0), 0.125f, 0.26, 0, 9);

        await Assert.That(tick).IsEqualTo(new(0, new(0.125, 0.0)));
    }

    [Test]
    [Arguments(-0.01)]
    [Arguments(0.01)]
    [Arguments(0.0624)]
    [Arguments(5.01)]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NegativeInfinity)]
    public async Task ComputeTick_WithOutOfRangeOrInvalidInterval_ThrowsArgumentOutOfRangeException(
        double intervalSeconds
    ) =>
        await Assert.That(() => SilkRefillCalculator.ComputeTick(new(0.0, 0.0), 1.0f, intervalSeconds, 0, 9))
            .Throws<ArgumentOutOfRangeException>();
}
