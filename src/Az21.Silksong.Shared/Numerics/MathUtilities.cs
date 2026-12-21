using System;

namespace Az21.Silksong.Shared.Numerics;

/// <summary>Provides shared numeric helpers.</summary>
public static class MathUtilities
{
    /// <summary>Linearly maps <paramref name="value" /> from [<paramref name="inMin" />, <paramref name="inMax" />] to [<paramref name="outMin" />, <paramref name="outMax" />], clamped to the output endpoints.</summary>
    /// <param name="value">Input value to map.</param>
    /// <param name="inMin">Start of the input range.</param>
    /// <param name="inMax">End of the input range. When equal to <paramref name="inMin" />, returns <paramref name="outMin" />.</param>
    /// <param name="outMin">Start of the output range.</param>
    /// <param name="outMax">End of the output range.</param>
    /// <returns>The mapped value clamped between <paramref name="outMin" /> and <paramref name="outMax" />, supporting inverted input or output ranges.</returns>
    public static float Remap(float value, float inMin, float inMax, float outMin, float outMax)
    {
        if (inMax == inMin) { return outMin; }

        float normalized = Math.Clamp((value - inMin) / (inMax - inMin), 0f, 1f);
        return outMin + (outMax - outMin) * normalized;
    }
}
