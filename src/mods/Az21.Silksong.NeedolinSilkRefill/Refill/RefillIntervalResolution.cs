using System;

namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Represents a validated silk refill interval in seconds and any adjustment applied during resolution.</summary>
internal readonly struct RefillIntervalResolution : IEquatable<RefillIntervalResolution>
{
    /// <summary>Initializes a resolved refill interval value.</summary>
    /// <param name="intervalSeconds">Validated wait time in seconds between silk chunks (<c>0.0</c> disables refill).</param>
    /// <param name="adjustment">Adjustment applied to produce <paramref name="intervalSeconds" />.</param>
    internal RefillIntervalResolution(double intervalSeconds, RefillIntervalAdjustment adjustment)
    {
        IntervalSeconds = intervalSeconds;
        Adjustment = adjustment;
    }

    /// <summary>Gets the validated wait time in seconds between silk chunks (<c>0.0</c> disables refill).</summary>
    internal double IntervalSeconds { get; }

    /// <summary>Gets the adjustment applied to the raw configured interval.</summary>
    internal RefillIntervalAdjustment Adjustment { get; }

    /// <inheritdoc />
    public bool Equals(RefillIntervalResolution other) =>
        IntervalSeconds.Equals(other.IntervalSeconds) && Adjustment == other.Adjustment;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is RefillIntervalResolution other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(IntervalSeconds, Adjustment);

    /// <summary>Returns <see langword="true" /> when both resolutions are equal.</summary>
    public static bool operator ==(RefillIntervalResolution left, RefillIntervalResolution right) => left.Equals(right);

    /// <summary>Returns <see langword="true" /> when both resolutions differ.</summary>
    public static bool operator !=(RefillIntervalResolution left, RefillIntervalResolution right) =>
        !left.Equals(right);
}
