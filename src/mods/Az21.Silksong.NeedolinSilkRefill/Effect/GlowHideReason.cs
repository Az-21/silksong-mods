namespace Az21.Silksong.NeedolinSilkRefill.Effect;

/// <summary>Identifies why the Sylphsong overhead glow is being hidden.</summary>
internal enum GlowHideReason
{
    /// <summary>Needolin performance stopped or the hero became unavailable before reaching max silk.</summary>
    Stopped,

    /// <summary>Silk reached its maximum capacity while performing.</summary>
    ReachedCap,
}
