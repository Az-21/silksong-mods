using System;

namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Tracks elapsed Needolin play time and emits whole silk refill chunks at the configured speed multiplier.</summary>
internal sealed class SilkRefillAccumulator
{
    private readonly int _speedMultiplier;
    private double _silkProgress;

    /// <summary>Initializes an accumulator targeting the given <paramref name="speedMultiplier" />.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="speedMultiplier" /> is outside the supported range.</exception>
    internal SilkRefillAccumulator(int speedMultiplier)
    {
        _ = SilkRefillCalculator.ComputeIntervalSeconds(speedMultiplier);
        _speedMultiplier = speedMultiplier;
    }

    /// <summary>Advances the refill progress and returns the clamped silk amount to grant this frame.</summary>
    internal int Advance(float deltaTime, int currentSilk, int currentSilkMax)
    {
        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(
            _silkProgress,
            deltaTime,
            _speedMultiplier,
            currentSilk,
            currentSilkMax
        );
        _silkProgress = tick.NextProgress;
        return tick.GrantedSilk;
    }

    /// <summary>Clears any partially accumulated refill progress.</summary>
    internal void Reset() => _silkProgress = 0.0;
}
