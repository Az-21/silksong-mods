using System;

using Az21.Silksong.NeedolinSilkRefill.Effect;

namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Computes Needolin silk refill intervals, caps, ticks, and visual hide reasons.</summary>
internal static class SilkRefillCalculator
{
    /// <summary>Base duration in seconds between silk refills at 1x speed.</summary>
    internal const float BaseIntervalSeconds = 1.0f;

    /// <summary>Minimum supported speed multiplier.</summary>
    internal const int MinSpeedMultiplier = 1;

    /// <summary>Maximum supported speed multiplier.</summary>
    internal const int MaxSpeedMultiplier = 5;

    private const double WholeSilkUnit = 1.0;

    /// <summary>Returns the interval in seconds for one silk refill at <paramref name="speedMultiplier" />.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="speedMultiplier" /> is outside [<see cref="MinSpeedMultiplier" />, <see cref="MaxSpeedMultiplier" />].</exception>
    internal static float ComputeIntervalSeconds(int speedMultiplier)
    {
        if (speedMultiplier < MinSpeedMultiplier || speedMultiplier > MaxSpeedMultiplier)
        {
            throw new ArgumentOutOfRangeException(
                nameof(speedMultiplier),
                speedMultiplier,
                $"Speed multiplier must be between {MinSpeedMultiplier} and {MaxSpeedMultiplier}."
            );
        }

        return BaseIntervalSeconds / speedMultiplier;
    }

    /// <summary>Computes how much silk to grant given a requested chunk count without exceeding <paramref name="currentSilkMax" />.</summary>
    internal static int ComputeGrantAmount(int requestedAmount, int currentSilk, int currentSilkMax)
    {
        if (requestedAmount <= 0) { return 0; }

        int clampedMax = Math.Max(0, currentSilkMax);
        int headroom = clampedMax - currentSilk;
        if (headroom <= 0) { return 0; }

        return Math.Min(requestedAmount, headroom);
    }

    /// <summary>Advances refill progress purely for one frame and returns the clamped silk grant and updated fractional progress.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="speedMultiplier" /> is outside [<see cref="MinSpeedMultiplier" />, <see cref="MaxSpeedMultiplier" />].</exception>
    internal static SilkRefillTickResult ComputeTick(
        double previousProgress,
        float deltaTime,
        int speedMultiplier,
        int currentSilk,
        int currentSilkMax
    )
    {
        _ = ComputeIntervalSeconds(speedMultiplier);

        if (!(deltaTime > 0f) || float.IsInfinity(deltaTime)) { return new(0, previousProgress); }

        int clampedMax = Math.Max(0, currentSilkMax);
        int headroom = clampedMax - currentSilk;
        if (headroom <= 0) { return new(0, 0.0); }

        // Accumulate in double silk units to avoid single-precision division drift (such as 1f / 3f).
        double sanitizedProgress = double.IsNaN(previousProgress) || previousProgress < 0.0 ? 0.0 : previousProgress;
        double updatedProgress = sanitizedProgress + (double)deltaTime * speedMultiplier;
        if (updatedProgress < WholeSilkUnit) { return new(0, updatedProgress); }

        double rawChunks = Math.Floor(updatedProgress);
        if (rawChunks >= headroom) { return new(headroom, 0.0); }

        return new((int)rawChunks, updatedProgress - rawChunks);
    }

    /// <summary>Determines whether the HUD silk spool should display an active refill chunk animation.</summary>
    internal static bool ShouldShowSpoolRefill(bool isPerforming, int currentSilk, int currentSilkMax) =>
        isPerforming && currentSilk < Math.Max(0, currentSilkMax);

    /// <summary>Determines the glow hide reason when refill visuals are not active.</summary>
    internal static GlowHideReason ComputeGlowHideReason(bool isPerforming, int currentSilk, int currentSilkMax) =>
        isPerforming && currentSilk >= Math.Max(0, currentSilkMax) ? GlowHideReason.ReachedCap : GlowHideReason.Stopped;
}
