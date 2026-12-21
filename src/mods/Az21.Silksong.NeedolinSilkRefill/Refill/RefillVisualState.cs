namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Represents the visual feedback state for Needolin silk refill.</summary>
internal enum RefillVisualState
{
    /// <summary>Needolin performance stopped, the hero is unavailable, or the refill rate is zero.</summary>
    Stopped,

    /// <summary>Needolin is actively refilling silk below maximum capacity.</summary>
    Refilling,

    /// <summary>Needolin is active with a positive refill rate, but silk has reached maximum capacity.</summary>
    ReachedCap,
}
