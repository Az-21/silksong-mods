using System;
using System.Globalization;

namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Computes Needolin silk refill interval validation, startup delay, tick progression, and visual state decisions matching the vanilla <c>Eva Heal</c> FSM.</summary>
internal static class SilkRefillCalculator
{
    /// <summary>Wait duration in seconds that disables refill while still preventing Needolin silk drain.</summary>
    internal const double DisabledIntervalSeconds = 0.0;

    /// <summary>Minimum active wait duration in seconds between silk chunks (16 chunks per second).</summary>
    internal const double MinActiveIntervalSeconds = 0.0625;

    /// <summary>Maximum allowed wait duration in seconds between silk chunks.</summary>
    internal const double MaxIntervalSeconds = 5.0;

    /// <summary>Default wait duration in seconds between silk chunks, matching vanilla <c>Eva Heal</c>'s <c>At Bench</c> wait.</summary>
    internal const double DefaultIntervalSeconds = 0.26;

    /// <summary>Vanilla <c>Eva Heal</c> delay in seconds after spawning <c>Silk_Recharge_glow</c> before entering the <c>At Bench</c> refill loop.</summary>
    internal const double StartDelaySeconds = 1.0 / 6.0;

    /// <summary>Parses a configured wait interval string using invariant culture, defaulting invalid input to <see cref="DefaultIntervalSeconds" />.</summary>
    internal static RefillIntervalResolution ParseInterval(string? rawValue)
    {
        if (!double.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
        {
            return new(DefaultIntervalSeconds, RefillIntervalAdjustment.DefaultedInvalid);
        }

        return ResolveInterval(parsed);
    }

    /// <summary>Formats an interval in seconds with at least one fractional digit using invariant culture (for example, <c>0.26</c> or <c>1.0</c>).</summary>
    internal static string FormatSeconds(double seconds) =>
        seconds.ToString("0.0###############", CultureInfo.InvariantCulture);

    /// <summary>Validates and normalizes a raw configured wait interval in seconds, keeping <c>0.0</c> as disabled and clamping active values to [<see cref="MinActiveIntervalSeconds" />, <see cref="MaxIntervalSeconds" />].</summary>
    internal static RefillIntervalResolution ResolveInterval(double rawIntervalSeconds)
    {
        if (!double.IsFinite(rawIntervalSeconds))
        {
            return new(DefaultIntervalSeconds, RefillIntervalAdjustment.DefaultedInvalid);
        }

        if (rawIntervalSeconds < DisabledIntervalSeconds)
        {
            return new(DisabledIntervalSeconds, RefillIntervalAdjustment.ClampedToDisabled);
        }

        // Normalize -0.0 to +0.0.
        if (rawIntervalSeconds == 0.0) { return new(DisabledIntervalSeconds, RefillIntervalAdjustment.None); }

        if (rawIntervalSeconds < MinActiveIntervalSeconds)
        {
            return new(MinActiveIntervalSeconds, RefillIntervalAdjustment.ClampedToMinActive);
        }

        if (rawIntervalSeconds > MaxIntervalSeconds)
        {
            return new(MaxIntervalSeconds, RefillIntervalAdjustment.ClampedToMax);
        }

        return new(rawIntervalSeconds, RefillIntervalAdjustment.None);
    }

    /// <summary>Formats a warning message describing how a raw configured interval was adjusted, or returns <see langword="null" /> when no adjustment occurred.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="resolution" />.<see cref="RefillIntervalResolution.Adjustment" /> is not a defined value.</exception>
    internal static string? FormatAdjustmentWarning(
        string settingKey,
        string? rawValue,
        RefillIntervalResolution resolution
    )
    {
        string formatted = FormatSeconds(resolution.IntervalSeconds);
        return resolution.Adjustment switch
        {
            RefillIntervalAdjustment.None => null,
            RefillIntervalAdjustment.ClampedToDisabled =>
                $"Configured {settingKey} ('{rawValue}') is below {FormatSeconds(DisabledIntervalSeconds)}; clamping to {formatted} (refill disabled).",
            RefillIntervalAdjustment.ClampedToMinActive =>
                $"Configured {settingKey} ('{rawValue}') is below minimum active interval {FormatSeconds(MinActiveIntervalSeconds)}; clamping to {formatted}.",
            RefillIntervalAdjustment.ClampedToMax =>
                $"Configured {settingKey} ('{rawValue}') exceeds {FormatSeconds(MaxIntervalSeconds)}; clamping to {formatted}.",
            RefillIntervalAdjustment.DefaultedInvalid =>
                $"Configured {settingKey} ('{rawValue}') is invalid; defaulting to {formatted}.",
            _ => throw new ArgumentOutOfRangeException(
                nameof(resolution),
                resolution.Adjustment,
                "Unexpected refill interval adjustment."
            ),
        };
    }

    /// <summary>Advances the startup delay and chunk wait timer purely for one frame and returns the clamped silk grant and updated timer state.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="intervalSeconds" /> is non-finite, negative, above <see cref="MaxIntervalSeconds" />, or positive below <see cref="MinActiveIntervalSeconds" />.</exception>
    internal static SilkRefillTickResult ComputeTick(
        RefillTimerState previousTimer,
        float deltaTime,
        double intervalSeconds,
        int currentSilk,
        int currentSilkMax
    )
    {
        ValidateInterval(intervalSeconds);

        if (intervalSeconds == DisabledIntervalSeconds) { return new(0, RefillTimerState.Initial); }

        double sanitizedElapsed = SanitizeNonNegative(previousTimer.ElapsedSeconds);
        double sanitizedDelay = SanitizeNonNegative(previousTimer.StartDelaySeconds);
        if (!float.IsFinite(deltaTime) || deltaTime <= 0f) { return new(0, new(sanitizedElapsed, sanitizedDelay)); }

        int headroom = Math.Max(0, currentSilkMax) - currentSilk;
        if (headroom <= 0) { return new(0, RefillTimerState.Initial); }

        double remainingDelta = deltaTime;
        if (sanitizedDelay > 0.0)
        {
            if (remainingDelta < sanitizedDelay) { return new(0, new(0.0, sanitizedDelay - remainingDelta)); }

            remainingDelta -= sanitizedDelay;
        }

        double updatedElapsed = sanitizedElapsed + remainingDelta;
        if (updatedElapsed < intervalSeconds) { return new(0, new(updatedElapsed, 0.0)); }

        double rawChunks = Math.Floor(updatedElapsed / intervalSeconds);
        if (rawChunks >= headroom) { return new(headroom, RefillTimerState.Initial); }

        return new((int)rawChunks, new(updatedElapsed - rawChunks * intervalSeconds, 0.0));
    }

    /// <summary>Determines the refill visual state while performing for the current silk level and chunk wait interval.</summary>
    internal static RefillVisualState ComputeVisualState(int currentSilk, int currentSilkMax, double intervalSeconds)
    {
        if (!(intervalSeconds > DisabledIntervalSeconds)) { return RefillVisualState.Stopped; }

        return currentSilk < Math.Max(0, currentSilkMax) ? RefillVisualState.Refilling : RefillVisualState.ReachedCap;
    }

    private static double SanitizeNonNegative(double value) => double.IsFinite(value) && value >= 0.0 ? value : 0.0;

    private static void ValidateInterval(double intervalSeconds)
    {
        bool isDisabled = intervalSeconds == DisabledIntervalSeconds;
        bool isValidActive = double.IsFinite(intervalSeconds)
            && intervalSeconds >= MinActiveIntervalSeconds
            && intervalSeconds <= MaxIntervalSeconds;
        if (!isDisabled && !isValidActive)
        {
            throw new ArgumentOutOfRangeException(
                nameof(intervalSeconds),
                intervalSeconds,
                $"Silk refill interval must be {DisabledIntervalSeconds} or between {MinActiveIntervalSeconds} and {MaxIntervalSeconds} seconds."
            );
        }
    }
}
