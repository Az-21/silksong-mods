using System;

using Az21.Silksong.Shared.Unity;

using BepInEx.Logging;

using UnityEngine;

namespace Az21.Silksong.NeedolinSilkRefill.Effect;

/// <summary>Plays the vanilla <c>focus_ready</c> audio event used by the <c>Eva Heal</c> FSM on each silk chunk grant.</summary>
internal sealed class FocusReadyAudioPlayer
{
    private const string ClipName = "focus_ready";
    private const float PitchMin = 0.9f;
    private const float PitchMax = 1.1f;
    private const float Volume = 1.0f;
    private const float MissingClipRetryIntervalSeconds = 10.0f;

    private readonly ManualLogSource _logger;
    private AudioClip? _clip;
    private bool _loggedMissingClip;
    private float _nextLookupTime = float.NegativeInfinity;

    /// <summary>Initializes a player for the vanilla <c>focus_ready</c> clip.</summary>
    /// <param name="logger">Log source for missing-clip warnings.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="logger" /> is <see langword="null" />.</exception>
    internal FocusReadyAudioPlayer(ManualLogSource logger) =>
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    /// <summary>Spawns and plays <c>focus_ready</c> as a one-shot audio event at <paramref name="position" />, matching <c>Eva Heal</c>'s <c>PlayAudioEvent</c>. Must be called on the Unity main thread.</summary>
    internal void Play(Vector3 position)
    {
        AudioClip? clip = EnsureClip(Time.unscaledTime);
        if (clip == null) { return; }

        AudioEvent audioEvent = new()
        {
            Clip = clip, PitchMin = PitchMin, PitchMax = PitchMax, Volume = Volume,
        };
        _ = audioEvent.SpawnAndPlayOneShot(position);
    }

    private AudioClip? EnsureClip(float now)
    {
        if (_clip != null) { return _clip; }

        // Clear dead Unity wrapper references before checking the retry cooldown.
        _clip = null;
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
            _logger.LogWarning($"Could not find loaded audio clip '{ClipName}'; will retry periodically.");
        }

        return null;
    }
}
