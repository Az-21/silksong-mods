namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Describes how a raw configured silk refill interval was adjusted during validation.</summary>
internal enum RefillIntervalAdjustment
{
    /// <summary>The configured interval was already valid and inside the allowed range.</summary>
    None,

    /// <summary>The configured interval was negative and clamped to <see cref="SilkRefillCalculator.DisabledIntervalSeconds" />.</summary>
    ClampedToDisabled,

    /// <summary>The configured interval was positive but below <see cref="SilkRefillCalculator.MinActiveIntervalSeconds" /> and clamped up.</summary>
    ClampedToMinActive,

    /// <summary>The configured interval exceeded <see cref="SilkRefillCalculator.MaxIntervalSeconds" /> and was clamped down.</summary>
    ClampedToMax,

    /// <summary>The configured interval was non-numeric or non-finite and defaulted to <see cref="SilkRefillCalculator.DefaultIntervalSeconds" />.</summary>
    DefaultedInvalid,
}
