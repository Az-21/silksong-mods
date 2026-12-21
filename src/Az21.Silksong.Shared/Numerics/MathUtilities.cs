using System;

namespace Az21.Silksong.Shared.Numerics;

/// <summary>Provides shared numeric helpers.</summary>
public static class MathUtilities
{
    /// <summary>Clamps <paramref name="value" /> to [0, 1], returning <c>0f</c> when <paramref name="value" /> is <see cref="float.NaN" />.</summary>
    /// <param name="value">Input value to clamp.</param>
    /// <returns>The clamped value in [0, 1], or <c>0f</c> for <see cref="float.NaN" />.</returns>
    public static float Clamp01(float value)
    {
        if (float.IsNaN(value) || value <= 0f) { return 0f; }

        if (value >= 1f) { return 1f; }

        return value;
    }

    /// <summary>Linearly maps <paramref name="value" /> from [<paramref name="inMin" />, <paramref name="inMax" />] to [<paramref name="outMin" />, <paramref name="outMax" />], clamped to the output endpoints.</summary>
    /// <param name="value">Input value to map.</param>
    /// <param name="inMin">Start of the input range.</param>
    /// <param name="inMax">End of the input range. When equal to <paramref name="inMin" />, returns <paramref name="outMin" />.</param>
    /// <param name="outMin">Start of the output range.</param>
    /// <param name="outMax">End of the output range.</param>
    /// <returns>The mapped value clamped between <paramref name="outMin" /> and <paramref name="outMax" />, supporting inverted input or output ranges, or <see cref="float.NaN" /> when <paramref name="value" /> is <see cref="float.NaN" />.</returns>
    public static float Remap(float value, float inMin, float inMax, float outMin, float outMax)
    {
        if (float.IsNaN(value)) { return float.NaN; }

        if (inMax == inMin) { return outMin; }

        // Use double intermediates to prevent overflow on wide float ranges and preserve exact endpoints.
        double normalized = Math.Clamp(((double)value - inMin) / ((double)inMax - inMin), 0.0, 1.0);
        if (normalized == 0.0) { return outMin; }

        if (normalized == 1.0) { return outMax; }

        return (float)(outMin + ((double)outMax - outMin) * normalized);
    }
}
