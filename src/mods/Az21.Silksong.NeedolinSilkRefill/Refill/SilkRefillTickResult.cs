using System;

namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Represents the pure result of advancing the Needolin silk refill accumulator by one frame.</summary>
internal readonly struct SilkRefillTickResult : IEquatable<SilkRefillTickResult>
{
    /// <summary>Initializes a refill tick result.</summary>
    /// <param name="grantedSilk">Whole silk amount to grant this frame.</param>
    /// <param name="nextProgress">Updated fractional silk progress in [0, 1).</param>
    internal SilkRefillTickResult(int grantedSilk, double nextProgress)
    {
        GrantedSilk = grantedSilk;
        NextProgress = nextProgress;
    }

    /// <summary>Gets the whole silk amount to grant this frame.</summary>
    internal int GrantedSilk { get; }

    /// <summary>Gets the updated fractional silk progress in [0, 1).</summary>
    internal double NextProgress { get; }

    /// <inheritdoc />
    public bool Equals(SilkRefillTickResult other) =>
        GrantedSilk == other.GrantedSilk && NextProgress.Equals(other.NextProgress);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is SilkRefillTickResult other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(GrantedSilk, NextProgress);

    /// <summary>Returns <see langword="true" /> when both tick results are equal.</summary>
    public static bool operator ==(SilkRefillTickResult left, SilkRefillTickResult right) => left.Equals(right);

    /// <summary>Returns <see langword="true" /> when both tick results differ.</summary>
    public static bool operator !=(SilkRefillTickResult left, SilkRefillTickResult right) => !left.Equals(right);
}
