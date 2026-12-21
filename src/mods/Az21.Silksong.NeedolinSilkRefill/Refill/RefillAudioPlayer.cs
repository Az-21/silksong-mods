using System;

using Az21.Silksong.Shared.Unity;

using BepInEx.Logging;

using UnityEngine;

namespace Az21.Silksong.NeedolinSilkRefill.Refill;

/// <summary>Plays a cached silk-refill chime on a persistent Unity <see cref="AudioSource" />.</summary>
internal sealed class RefillAudioPlayer : IDisposable
{
    private const string GameObjectName = $"{Plugin.ObjectNamePrefix}.RefillAudio";
    private const string ClipName = "hornet_bind_ready";
    private const float MinPlaybackIntervalSeconds = 0.15f;
    private const float MissingClipRetryIntervalSeconds = 10.0f;

    private readonly PersistentAudioSource _audioSource = new(GameObjectName);
    private readonly ManualLogSource _logger;
    private readonly float _volume;
    private AudioClip? _clip;
    private bool _disposed;
    private float _lastPlayedTime = float.NegativeInfinity;
    private bool _loggedMissingClip;
    private float _nextLookupTime = float.NegativeInfinity;

    /// <summary>Initializes a refill chime player with the given logger and normalized playback volume.</summary>
    /// <param name="logger">Log source for missing-clip warnings.</param>
    /// <param name="volume">Normalized playback volume in [0, 1].</param>
    internal RefillAudioPlayer(ManualLogSource logger, float volume)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _volume = volume;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) { return; }

        _disposed = true;
        _audioSource.Dispose();
        _clip = null;
    }

    /// <summary>Plays the refill chime once if loaded and past the minimum cooldown. Must be called on the Unity main thread.</summary>
    internal void Play()
    {
        if (_disposed) { return; }

        float now = Time.unscaledTime;
        if (now - _lastPlayedTime < MinPlaybackIntervalSeconds) { return; }

        AudioClip? clip = EnsureClip(now);
        if (clip == null) { return; }

        _audioSource.SetMixerGroup(GameAudioMixer.TryResolveSfxGroup());
        if (_audioSource.TryPlayOneShot(clip, _volume)) { _lastPlayedTime = now; }
    }

    private AudioClip? EnsureClip(float now)
    {
        if (_clip != null) { return _clip; }

        if (now < _nextLookupTime) { return null; }

        _nextLookupTime = now + MissingClipRetryIntervalSeconds;
        AudioClip? found = UnityAssetLookup.FindLoadedByName<AudioClip>(ClipName);
        if (found != null)
        {
            _clip = found;
            _loggedMissingClip = false;
            return found;
        }

        if (!_loggedMissingClip)
        {
            _loggedMissingClip = true;
            _logger.LogWarning($"Could not find loaded refill audio clip '{ClipName}'; will retry periodically.");
        }

        return null;
    }
}
