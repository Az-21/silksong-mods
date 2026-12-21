using System;

using BepInEx.Logging;

using UnityEngine;

namespace Az21.Silksong.NeedolinSilkRefill.Effect;

/// <summary>Coordinates the Sylphsong bench overhead glow and alternating voice cues while Needolin silk refill is active.</summary>
internal sealed class SylphsongRefillEffect : IDisposable
{
    private readonly SylphsongAudioPlayer _audioPlayer;
    private readonly SylphsongGlowController _glowController;
    private bool _disposed;

    /// <summary>Initializes the Sylphsong overhead glow and voice cue coordinator.</summary>
    /// <param name="logger">Log source for asset load and diagnostic messages.</param>
    /// <param name="offsetY">Vertical local offset applied to the glow prefab.</param>
    /// <param name="volume">Normalized playback volume in [0, 1].</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="logger" /> is <see langword="null" />.</exception>
    internal SylphsongRefillEffect(ManualLogSource logger, float offsetY, float volume)
    {
        if (logger is null) { throw new ArgumentNullException(nameof(logger)); }

        _glowController = new(logger, offsetY);
        _audioPlayer = new(logger, volume);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) { return; }

        _disposed = true;
        _audioPlayer.Dispose();
        _glowController.Dispose();
    }

    /// <summary>Displays the overhead glow on <paramref name="heroTransform" />. Must be called on the Unity main thread.</summary>
    internal void ShowGlow(Transform heroTransform)
    {
        if (_disposed) { return; }

        _glowController.Show(heroTransform);
    }

    /// <summary>Starts the next alternating Sylphsong voice cue if playback is idle. Must be called on the Unity main thread.</summary>
    internal void PlayAudioIfIdle()
    {
        if (_disposed) { return; }

        _audioPlayer.PlayIfIdle();
    }

    /// <summary>Hides the overhead glow with the event for <paramref name="reason" /> and stops active voice playback. Must be called on the Unity main thread.</summary>
    internal void Hide(GlowHideReason reason)
    {
        if (_disposed) { return; }

        _glowController.Hide(reason);
        _audioPlayer.Stop();
    }
}
