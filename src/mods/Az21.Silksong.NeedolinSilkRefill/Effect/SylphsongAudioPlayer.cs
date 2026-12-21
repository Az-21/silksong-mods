using System;

using Az21.Silksong.Shared.Audio;
using Az21.Silksong.Shared.Unity;

using BepInEx.Logging;

using UnityEngine;

using Random = UnityEngine.Random;

namespace Az21.Silksong.NeedolinSilkRefill.Effect;

/// <summary>Loads and alternates Sylphsong voice cue clips on a persistent <see cref="AudioSource" />.</summary>
internal sealed class SylphsongAudioPlayer : IDisposable
{
    private const string AudioObjectName = $"{Plugin.ObjectNamePrefix}.SylphsongAudio";

    private static readonly AssetDescriptor[] ClipDescriptors =
    {
        new("Eva_Bench_Heal_01", "Assets/Audio/HornetVoices/Eva/Eva_Bench_Heal_01.wav"),
        new("Eva_Bench_Heal_02", "Assets/Audio/HornetVoices/Eva/Eva_Bench_Heal_02.wav"),
    };

    private static readonly string[] ClipNames = BuildClipNames(ClipDescriptors);

    private readonly PersistentAudioSource _audioSource = new(AudioObjectName);
    private readonly int[] _availableSlotIndices = new int[ClipDescriptors.Length];
    private readonly ClipCycleSelector _clipSelector = new();
    private readonly AddressableAssetSlot<AudioClip>[] _clipSlots;
    private readonly float _volume;
    private bool _disposed;
    private bool _isActive;
    private bool _seededLoadedClips;

    /// <summary>Initializes a Sylphsong voice cue player with the given logger and normalized playback volume.</summary>
    /// <param name="logger">Log source for asset load messages.</param>
    /// <param name="volume">Normalized playback volume in [0, 1].</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="logger" /> is <see langword="null" />.</exception>
    internal SylphsongAudioPlayer(ManualLogSource logger, float volume)
    {
        if (logger is null) { throw new ArgumentNullException(nameof(logger)); }

        _volume = volume;
        _clipSlots = new AddressableAssetSlot<AudioClip>[ClipDescriptors.Length];
        for (int i = 0; i < ClipDescriptors.Length; i++) { _clipSlots[i] = new(logger, ClipDescriptors[i]); }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) { return; }

        _disposed = true;
        _audioSource.Dispose();
        for (int i = 0; i < _clipSlots.Length; i++) { _clipSlots[i].Dispose(); }

        _clipSelector.Reset();
        _isActive = false;
    }

    /// <summary>Starts the next alternating Sylphsong voice clip if playback is currently idle. Must be called on the Unity main thread.</summary>
    internal void PlayIfIdle()
    {
        if (_disposed) { return; }

        if (_isActive && _audioSource.IsPlaying) { return; }

        EnsureClips();
        int availableCount = CollectAvailableSlotIndices();
        if (availableCount == 0) { return; }

        ReadOnlySpan<int> availableSlots = _availableSlotIndices.AsSpan(0, availableCount);
        int selectedSlot = _clipSelector.SelectNextSlot(availableSlots, maxExclusive => Random.Range(0, maxExclusive));
        if (selectedSlot < 0) { return; }

        _audioSource.SetMixerGroup(GameAudioMixer.TryResolveSfxGroup());
        if (_audioSource.TryPlay(_clipSlots[selectedSlot].Asset, _volume)) { _isActive = true; }
    }

    /// <summary>Stops the active Sylphsong voice cue if one is playing. Must be called on the Unity main thread.</summary>
    internal void Stop()
    {
        if (_disposed || !_isActive) { return; }

        _isActive = false;
        _audioSource.Stop();
    }

    private static string[] BuildClipNames(AssetDescriptor[] descriptors)
    {
        string[] names = new string[descriptors.Length];
        for (int i = 0; i < descriptors.Length; i++) { names[i] = descriptors[i].Name; }

        return names;
    }

    private void EnsureClips()
    {
        if (!_seededLoadedClips)
        {
            _seededLoadedClips = true;
            AudioClip?[] found = new AudioClip?[ClipNames.Length];
            _ = UnityAssetLookup.FindLoadedByNames(ClipNames, found);
            for (int i = 0; i < found.Length; i++) { _clipSlots[i].TrySeedLoaded(found[i]); }
        }

        for (int i = 0; i < _clipSlots.Length; i++) { _ = _clipSlots[i].EnsureLoaded(); }
    }

    private int CollectAvailableSlotIndices()
    {
        int count = 0;
        for (int i = 0; i < _clipSlots.Length; i++)
        {
            if (!_clipSlots[i].HasLiveAsset) { continue; }

            _availableSlotIndices[count] = i;
            count++;
        }

        return count;
    }
}
