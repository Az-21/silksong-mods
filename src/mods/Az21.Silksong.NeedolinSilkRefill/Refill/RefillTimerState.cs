using System;

namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Represents the Needolin silk refill startup delay and chunk wait timer state.</summary>
internal readonly struct RefillTimerState : IEquatable<RefillTimerState>
{
    /// <summary>Initial timer state with zero elapsed wait time and the full vanilla startup delay.</summary>
    internal static readonly RefillTimerState Initial = new(0.0, SilkRefillCalculator.StartDelaySeconds);

    /// <summary>Initializes a refill timer state.</summary>
    /// <param name="elapsedSeconds">Elapsed wait time in seconds toward the next silk chunk.</param>
    /// <param name="startDelaySeconds">Remaining startup delay in seconds before chunk wait timing begins.</param>
    internal RefillTimerState(double elapsedSeconds, double startDelaySeconds)
    {
        ElapsedSeconds = elapsedSeconds;
        StartDelaySeconds = startDelaySeconds;
    }

    /// <summary>Gets the elapsed wait time in seconds toward the next silk chunk.</summary>
    internal double ElapsedSeconds { get; }

    /// <summary>Gets the remaining startup delay in seconds before chunk wait timing begins.</summary>
    internal double StartDelaySeconds { get; }

    /// <inheritdoc />
    public bool Equals(RefillTimerState other) =>
        ElapsedSeconds.Equals(other.ElapsedSeconds) && StartDelaySeconds.Equals(other.StartDelaySeconds);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is RefillTimerState other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(ElapsedSeconds, StartDelaySeconds);

    /// <summary>Returns <see langword="true" /> when both timer states are equal.</summary>
    public static bool operator ==(RefillTimerState left, RefillTimerState right) => left.Equals(right);

    /// <summary>Returns <see langword="true" /> when both timer states differ.</summary>
    public static bool operator !=(RefillTimerState left, RefillTimerState right) => !left.Equals(right);
}
