using System;

using BepInEx.Logging;

namespace Az21.Silksong.Shared.Logging;

/// <summary>Provides shared logging extensions for BepInEx <see cref="ManualLogSource" /> instances.</summary>
public static class ManualLogSourceExtensions
{
    /// <summary>Logs a standard loaded message for a plugin.</summary>
    /// <param name="logger">Log source that receives the message.</param>
    /// <param name="name">Display name of the loaded plugin.</param>
    /// <param name="version">Version string of the loaded plugin.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="logger" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name" /> or <paramref name="version" /> is <see langword="null" /> or whitespace.</exception>
    public static void LogLoaded(this ManualLogSource logger, string name, string version)
    {
        if (logger is null) { throw new ArgumentNullException(nameof(logger)); }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Plugin name must not be null or whitespace.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(version))
        {
            throw new ArgumentException("Plugin version must not be null or whitespace.", nameof(version));
        }

        logger.LogInfo($"{name} v{version} loaded");
    }
}
