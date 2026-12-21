namespace Az21.Silksong.NeedolinSilkRefill;

/// <summary>Exposes the compile-time speed multiplier selected by the MSBuild <c>RefillSpeedMultiplier</c> property.</summary>
internal static class RefillVariantInfo
{
#if REFILL_SPEED_1X
    internal const int SpeedMultiplier = 1;
#elif REFILL_SPEED_2X
    internal const int SpeedMultiplier = 2;
#elif REFILL_SPEED_3X
    internal const int SpeedMultiplier = 3;
#elif REFILL_SPEED_4X
    internal const int SpeedMultiplier = 4;
#elif REFILL_SPEED_5X
    internal const int SpeedMultiplier = 5;
#else
#error RefillSpeedMultiplier must be 1, 2, 3, 4, or 5.
#endif
}
