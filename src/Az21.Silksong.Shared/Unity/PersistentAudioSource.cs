using System;

using Az21.Silksong.Shared.Numerics;

using UnityEngine;
using UnityEngine.Audio;

using Object = UnityEngine.Object;

namespace Az21.Silksong.Shared.Unity;

/// <summary>Owns a lazily created persistent <see cref="AudioSource" /> attached to a <see cref="Object.DontDestroyOnLoad" /> host object.</summary>
public sealed class PersistentAudioSource : IDisposable
{
    private readonly string _gameObjectName;
    private readonly bool _loop;
    private AudioSource? _audioSource;
    private bool _disposed;
    private GameObject? _hostObject;
    private AudioMixerGroup? _mixerGroup;

    /// <summary>Initializes a persistent audio source host with the given object name, looping behavior, and optional mixer group.</summary>
    /// <param name="gameObjectName">Name assigned to the created host <see cref="GameObject" />.</param>
    /// <param name="loop">Whether playback loops automatically until stopped.</param>
    /// <param name="mixerGroup">Optional output mixer group used for game volume integration.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="gameObjectName" /> is <see langword="null" /> or whitespace.</exception>
    public PersistentAudioSource(string gameObjectName, bool loop = false, AudioMixerGroup? mixerGroup = null)
    {
        _gameObjectName = Guard.NotNullOrWhiteSpace(gameObjectName, nameof(gameObjectName), "GameObject name");
        _loop = loop;
        _mixerGroup = mixerGroup;
    }

    /// <summary>Gets a value indicating whether the underlying <see cref="AudioSource" /> exists and is currently playing.</summary>
    public bool IsPlaying => !_disposed && _audioSource != null && _audioSource.isPlaying;

    /// <summary>Stops playback and destroys the host <see cref="GameObject" />. Must be called on the Unity main thread.</summary>
    public void Dispose()
    {
        if (_disposed) { return; }

        _disposed = true;
        if (_audioSource != null) { _audioSource.Stop(); }

        if (_hostObject != null) { Object.Destroy(_hostObject); }

        _hostObject = null;
        _audioSource = null;
        _mixerGroup = null;
    }

    /// <summary>Assigns the output mixer group applied to the underlying <see cref="AudioSource" />. Must be called on the Unity main thread.</summary>
    /// <param name="mixerGroup">Output mixer group, or <see langword="null" /> to clear it.</param>
    public void SetMixerGroup(AudioMixerGroup? mixerGroup)
    {
        if (_disposed || _mixerGroup == mixerGroup) { return; }

        _mixerGroup = mixerGroup;
        if (_audioSource != null) { _audioSource.outputAudioMixerGroup = mixerGroup; }
    }

    /// <summary>Plays <paramref name="clip" /> once via <see cref="AudioSource.PlayOneShot(AudioClip, float)" />. Must be called on the Unity main thread.</summary>
    /// <param name="clip">Clip to play.</param>
    /// <param name="volume">Normalized playback volume clamped to [0, 1]; <see cref="float.NaN" /> maps to <c>0f</c>.</param>
    /// <returns><see langword="true" /> when playback started; <see langword="false" /> if disposed or <paramref name="clip" /> is destroyed or null.</returns>
    public bool TryPlayOneShot(AudioClip? clip, float volume)
    {
        if (_disposed || clip == null) { return false; }

        AudioSource source = EnsureAudioSource();
        source.PlayOneShot(clip, MathUtilities.Clamp01(volume));
        return true;
    }

    /// <summary>Replaces the active clip and starts playback. Must be called on the Unity main thread.</summary>
    /// <param name="clip">Clip to play.</param>
    /// <param name="volume">Normalized playback volume clamped to [0, 1]; <see cref="float.NaN" /> maps to <c>0f</c>.</param>
    /// <returns><see langword="true" /> when playback started; <see langword="false" /> if disposed or <paramref name="clip" /> is destroyed or null.</returns>
    public bool TryPlay(AudioClip? clip, float volume)
    {
        if (_disposed || clip == null) { return false; }

        AudioSource source = EnsureAudioSource();
        source.clip = clip;
        source.volume = MathUtilities.Clamp01(volume);
        source.Play();
        return true;
    }

    /// <summary>Stops active playback if the audio source has been created. Must be called on the Unity main thread.</summary>
    public void Stop()
    {
        if (_disposed || _audioSource == null) { return; }

        _audioSource.Stop();
    }

    private AudioSource EnsureAudioSource()
    {
        if (_audioSource != null) { return _audioSource; }

        GameObject host = new(_gameObjectName);
        Object.DontDestroyOnLoad(host);
        _hostObject = host;

        AudioSource source = host.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = _loop;
        source.outputAudioMixerGroup = _mixerGroup;
        _audioSource = source;
        return source;
    }
}
