using System;

namespace Az21.Silksong.Shared;

/// <summary>Provides shared argument validation helpers with consistent error messages.</summary>
public static class Guard
{
    /// <summary>Ensures <paramref name="value" /> is not <see langword="null" /> or whitespace and returns it.</summary>
    /// <param name="value">Input string to validate.</param>
    /// <param name="paramName">Caller parameter name included in the thrown exception.</param>
    /// <param name="displayName">Human-readable label describing the value in the error message.</param>
    /// <returns>The validated non-blank string.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value" /> is <see langword="null" /> or whitespace.</exception>
    public static string NotNullOrWhiteSpace(string? value, string paramName, string displayName)
    {
        if (value is null || string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{displayName} must not be null or whitespace.", paramName);
        }

        return value;
    }
}
