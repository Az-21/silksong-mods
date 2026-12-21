using System;

using Az21.Silksong.Shared.Unity;

using BepInEx.Logging;

using UnityEngine;

using Object = UnityEngine.Object;

namespace Az21.Silksong.NeedolinSilkRefill.Effect;

/// <summary>Loads, attaches, and controls the Sylphsong overhead glow prefab and its PlayMaker state events.</summary>
internal sealed class SylphsongGlowController : IDisposable
{
    private const string GlowInstanceName = $"{Plugin.ObjectNamePrefix}.SylphsongGlow";
    private const string GlowStopEventName = "STOP";
    private const string GlowMaxEventName = "MAX";
    private const string MissingClipLabel = "<none>";

    private static readonly AssetDescriptor GlowPrefabDescriptor = new(
        "Silk_Recharge_glow",
        "Assets/Sprites/Effects/Bench_Silk_Recharge/Silk_Recharge_glow.prefab"
    );

    private readonly ManualLogSource _logger;
    private readonly Vector3 _offset;
    private readonly AddressableAssetSlot<GameObject> _prefabSlot;
    private bool _disposed;
    private PlayMakerFSM? _glowFsm;
    private GameObject? _glowInstance;
    private bool _isGlowVisible;
    private bool _loggedPrefabDetails;
    private bool _seededLoadedPrefab;

    /// <summary>Initializes a glow controller with the given logger and vertical local offset above the hero.</summary>
    /// <param name="logger">Log source for asset load and diagnostic messages.</param>
    /// <param name="offsetY">Vertical local offset applied when attaching the glow prefab.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="logger" /> is <see langword="null" />.</exception>
    internal SylphsongGlowController(ManualLogSource logger, float offsetY)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _offset = new(0f, offsetY, 0f);
        _prefabSlot = new(logger, GlowPrefabDescriptor);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) { return; }

        _disposed = true;
        if (_glowInstance != null) { Object.Destroy(_glowInstance); }

        _prefabSlot.Dispose();
        _glowFsm = null;
        _glowInstance = null;
        _isGlowVisible = false;
    }

    /// <summary>Displays the glow prefab above <paramref name="heroTransform" />. Must be called on the Unity main thread.</summary>
    internal void Show(Transform heroTransform)
    {
        if (_disposed || heroTransform == null) { return; }

        GameObject? prefab = EnsureGlowPrefab();
        if (prefab == null) { return; }

        if (!_loggedPrefabDetails)
        {
            _loggedPrefabDetails = true;
            LogPrefabDetails(prefab);
        }

        // If a previous instance is still fading out from STOP/MAX, replace it so Appear replays cleanly.
        if (!_isGlowVisible && _glowInstance != null && _glowInstance.activeSelf)
        {
            Object.Destroy(_glowInstance);
            _glowInstance = null;
            _glowFsm = null;
        }

        if (_glowInstance == null)
        {
            GameObject created = Object.Instantiate(prefab, heroTransform);
            created.name = GlowInstanceName;
            created.transform.localPosition = _offset;
            _glowInstance = created;
            _glowFsm = created.GetComponent<PlayMakerFSM>();
        }
        else
        {
            if (_glowInstance.transform.parent != heroTransform)
            {
                _glowInstance.transform.SetParent(heroTransform, false);
            }

            _glowInstance.transform.localPosition = _offset;
        }

        if (!_isGlowVisible || !_glowInstance.activeSelf)
        {
            _glowInstance.SetActive(true);
            _isGlowVisible = true;
        }
    }

    /// <summary>Triggers the fade-out event matching <paramref name="reason" /> if the glow is currently visible. Must be called on the Unity main thread.</summary>
    internal void Hide(GlowHideReason reason)
    {
        if (_disposed || !_isGlowVisible) { return; }

        _isGlowVisible = false;
        if (_glowInstance == null) { return; }

        if (_glowFsm != null)
        {
            string eventName = reason switch
            {
                GlowHideReason.Stopped => GlowStopEventName,
                GlowHideReason.ReachedCap => GlowMaxEventName,
                _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unexpected glow hide reason."),
            };

            _glowFsm.SendEvent(eventName);
            return;
        }

        _glowInstance.SetActive(false);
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

    private void LogPrefabDetails(GameObject prefab)
    {
        AudioSource[] sources = prefab.GetComponentsInChildren<AudioSource>(true);
        for (int i = 0; i < sources.Length; i++)
        {
            AudioSource source = sources[i];
            string clipName = source.clip != null ? source.clip.name : MissingClipLabel;
            _logger.LogDebug(
                $"Sylphsong prefab AudioSource '{source.gameObject.name}': clip={clipName}, vol={source.volume}, pitch={source.pitch}, loop={source.loop}, playOnAwake={source.playOnAwake}."
            );
        }

        PlayMakerFSM[] fsms = prefab.GetComponentsInChildren<PlayMakerFSM>(true);
        for (int i = 0; i < fsms.Length; i++)
        {
            PlayMakerFSM fsm = fsms[i];
            _logger.LogDebug($"Sylphsong prefab FSM '{fsm.gameObject.name}': fsmName={fsm.FsmName}.");
        }
    }
}
