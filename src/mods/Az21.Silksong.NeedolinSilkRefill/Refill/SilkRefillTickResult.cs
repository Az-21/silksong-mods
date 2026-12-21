using System;

namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Represents the pure result of advancing the Needolin silk refill timers by one frame.</summary>
internal readonly struct SilkRefillTickResult : IEquatable<SilkRefillTickResult>
{
    /// <summary>Initializes a refill tick result.</summary>
    /// <param name="grantedSilk">Whole silk amount to grant this frame.</param>
    /// <param name="nextTimer">Updated refill timer state after advancing one frame.</param>
    internal SilkRefillTickResult(int grantedSilk, RefillTimerState nextTimer)
    {
        GrantedSilk = grantedSilk;
        NextTimer = nextTimer;
    }

    /// <summary>Gets the whole silk amount to grant this frame.</summary>
    internal int GrantedSilk { get; }

    /// <summary>Gets the updated refill timer state after advancing one frame.</summary>
    internal RefillTimerState NextTimer { get; }

    /// <inheritdoc />
    public bool Equals(SilkRefillTickResult other) =>
        GrantedSilk == other.GrantedSilk && NextTimer.Equals(other.NextTimer);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is SilkRefillTickResult other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(GrantedSilk, NextTimer);

    /// <summary>Returns <see langword="true" /> when both tick results are equal.</summary>
    public static bool operator ==(SilkRefillTickResult left, SilkRefillTickResult right) => left.Equals(right);

    /// <summary>Returns <see langword="true" /> when both tick results differ.</summary>
    public static bool operator !=(SilkRefillTickResult left, SilkRefillTickResult right) => !left.Equals(right);
}
