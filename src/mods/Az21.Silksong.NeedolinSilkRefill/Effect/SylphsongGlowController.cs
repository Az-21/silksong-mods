using System;

using Az21.Silksong.Shared.Unity;

using BepInEx.Logging;

using UnityEngine;

namespace Az21.Silksong.NeedolinSilkRefill.Effect;

/// <summary>Spawns and controls the vanilla <c>Silk_Recharge_glow</c> prefab via the global object pool, letting the prefab's own <c>Voice Audio</c> and PlayMaker FSM handle visuals and Sylphsong voice cues.</summary>
internal sealed class SylphsongGlowController : IDisposable
{
    private const string GlowStopEventName = "STOP";
    private const string GlowMaxEventName = "MAX";

    private static readonly AssetDescriptor GlowPrefabDescriptor = new(
        "Silk_Recharge_glow",
        "Assets/Sprites/Effects/Bench_Silk_Recharge/Silk_Recharge_glow.prefab"
    );

    private readonly AddressableAssetSlot<GameObject> _prefabSlot;
    private bool _disposed;
    private PlayMakerFSM? _glowFsm;
    private GameObject? _glowInstance;
    private bool _seededLoadedPrefab;

    /// <summary>Initializes a glow controller with the given logger.</summary>
    /// <param name="logger">Log source for asset load messages.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="logger" /> is <see langword="null" />.</exception>
    internal SylphsongGlowController(ManualLogSource logger)
    {
        if (logger is null) { throw new ArgumentNullException(nameof(logger)); }

        _prefabSlot = new(logger, GlowPrefabDescriptor);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) { return; }

        Hide();
        _disposed = true;
        _prefabSlot.Dispose();
    }

    /// <summary>Spawns <c>Silk_Recharge_glow</c> at <paramref name="heroTransform" /> if not already active, or keeps an active instance positioned at the hero. Must be called on the Unity main thread.</summary>
    internal void Show(Transform heroTransform)
    {
        if (_disposed || heroTransform == null) { return; }

        if (_glowInstance != null && _glowInstance.activeSelf)
        {
            _glowInstance.transform.position = heroTransform.position;
            return;
        }

        _glowInstance = null;
        _glowFsm = null;

        GameObject? prefab = EnsureGlowPrefab();
        if (prefab == null) { return; }

        // Matches Eva Heal's SpawnObjectFromGlobalPool action; RecycleSelf returns the instance when STOP/MAX finishes.
        GameObject spawned = prefab.Spawn(heroTransform.position);
        spawned.transform.eulerAngles = heroTransform.eulerAngles;
        _glowInstance = spawned;
        _glowFsm = spawned.GetComponent<PlayMakerFSM>();
    }

    /// <summary>Triggers the <c>STOP</c> fade-out event on the active glow instance. Must be called on the Unity main thread.</summary>
    internal void Hide() => HideWithEvent(GlowStopEventName);

    /// <summary>Triggers the <c>MAX</c> fade-out event on the active glow instance. Must be called on the Unity main thread.</summary>
    internal void HideAtCap() => HideWithEvent(GlowMaxEventName);

    private void HideWithEvent(string eventName)
    {
        if (_disposed) { return; }

        GameObject? instance = _glowInstance;
        PlayMakerFSM? fsm = _glowFsm;
        _glowInstance = null;
        _glowFsm = null;
        if (instance == null || !instance.activeSelf) { return; }

        if (fsm != null)
        {
            fsm.SendEvent(eventName);
            return;
        }

        instance.Recycle();
    }

    private GameObject? EnsureGlowPrefab()
    {
        if (!_seededLoadedPrefab)
        {
            _seededLoadedPrefab = true;
            GameObject? found = UnityAssetLookup.FindLoadedByName<GameObject>(GlowPrefabDescriptor.Name);
            _prefabSlot.TrySeedLoaded(found);
        }

        return _prefabSlot.EnsureLoaded();
    }
}
