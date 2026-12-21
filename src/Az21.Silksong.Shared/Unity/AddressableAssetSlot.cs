using System;

using BepInEx.Logging;

using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

using Object = UnityEngine.Object;

namespace Az21.Silksong.Shared.Unity;

/// <summary>Owns a lazily resolved Addressables asset reference and its handle lifecycle.</summary>
/// <typeparam name="T">Unity asset type managed by this slot.</typeparam>
public sealed class AddressableAssetSlot<T> : IDisposable where T : Object
{
    private readonly Action<AsyncOperationHandle<T>> _completedCallback;
    private readonly AssetDescriptor _descriptor;
    private readonly ManualLogSource _logger;
    private T? _asset;
    private bool _disposed;
    private AsyncOperationHandle<T> _handle;

    /// <summary>Initializes a new lazy asset slot for the given asset descriptor.</summary>
    /// <param name="logger">Log source for load success and failure messages.</param>
    /// <param name="descriptor">Asset name and Addressables key.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="logger" /> is <see langword="null" />.</exception>
    public AddressableAssetSlot(ManualLogSource logger, AssetDescriptor descriptor)
    {
        if (logger is null) { throw new ArgumentNullException(nameof(logger)); }

        _logger = logger;
        _descriptor = descriptor;
        _completedCallback = OnLoadCompleted;
    }

    /// <summary>Initializes a new lazy asset slot for the given display name and Addressables address.</summary>
    /// <param name="logger">Log source for load success and failure messages.</param>
    /// <param name="assetName">Short asset name used in log messages.</param>
    /// <param name="address">Addressables key passed to <see cref="Addressables.LoadAssetAsync{TObject}(object)" />.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="logger" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="assetName" /> or <paramref name="address" /> is <see langword="null" /> or whitespace.</exception>
    public AddressableAssetSlot(ManualLogSource logger, string assetName, string address) : this(
        logger,
        new(assetName, address)
    ) { }

    /// <summary>Gets the current lifecycle state of the slot.</summary>
    public AssetLoadState State { get; private set; } = AssetLoadState.Unloaded;

    /// <summary>Gets the currently cached live asset, or <see langword="null" /> when not loaded or destroyed.</summary>
    public T? Asset => !_disposed && _asset != null ? _asset : null;

    /// <summary>Gets a value indicating whether the slot currently holds a live asset reference.</summary>
    public bool HasLiveAsset => !_disposed && _asset != null;

    /// <summary>Releases any owned Addressables handle and clears cached references. Must be called on the Unity main thread.</summary>
    public void Dispose()
    {
        if (_disposed) { return; }

        _disposed = true;
        ReleaseHandle();
        _asset = null;
        State = AssetLoadState.Unloaded;
    }

    /// <summary>Seeds the slot with an already-loaded non-Addressables asset without starting an Addressables load.</summary>
    /// <param name="asset">Candidate loaded asset.</param>
    /// <returns><see langword="true" /> when the asset was accepted; <see langword="false" /> if disposed or <paramref name="asset" /> is null or destroyed.</returns>
    public bool TrySeedLoaded(T? asset)
    {
        if (_disposed || asset == null) { return false; }

        _asset = asset;
        State = AssetLoadState.Loaded;
        _logger.LogInfo($"Found loaded asset {_descriptor.Name}.");
        return true;
    }

    /// <summary>Returns the live asset if available, or starts an asynchronous Addressables load when permitted by <see cref="AssetLoadPolicy" />. Must be called on the Unity main thread.</summary>
    /// <returns>The live asset, or <see langword="null" /> while loading or after failure.</returns>
    public T? EnsureLoaded()
    {
        if (_disposed) { return null; }

        if (_asset != null) { return _asset; }

        // Clear dead Unity wrapper references before evaluating load transitions.
        _asset = null;

        AssetLoadAction action = AssetLoadPolicy.EvaluateEnsure(State, false, _handle.IsValid());
        if (action == AssetLoadAction.StartAddressablesLoad) { StartLoad(); }

        return _asset != null ? _asset : null;
    }

    private void StartLoad()
    {
        State = AssetLoadState.Loading;
        try
        {
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(_descriptor.Address);
            _handle = handle;
            handle.Completed += _completedCallback;
        }
        catch (Exception ex)
        {
            _handle = default(AsyncOperationHandle<T>);
            State = AssetLoadState.Failed;
            _logger.LogWarning($"Failed to start Addressables load for {_descriptor.Address}: {ex.Message}");
        }
    }

    private void OnLoadCompleted(AsyncOperationHandle<T> handle)
    {
        bool succeeded = handle.Status == AsyncOperationStatus.Succeeded;
        bool hasResult = handle.Result != null;
        AssetLoadCompletionDecision decision = AssetLoadPolicy.EvaluateCompletion(_disposed, succeeded, hasResult);

        if (_disposed) { return; }

        State = decision.NextState;
        if (decision.ShouldStoreResult)
        {
            _asset = handle.Result;
            _logger.LogInfo($"Loaded asset {_descriptor.Name} via Addressables.");
            return;
        }

        if (decision.ShouldReleaseHandle) { ReleaseHandle(); }

        string detail = handle.OperationException is not null ? $"; error: {handle.OperationException.Message}" : "";
        _logger.LogWarning($"Failed to load {_descriptor.Address} via Addressables (status: {handle.Status}{detail}).");
    }

    private void ReleaseHandle()
    {
        if (!_handle.IsValid()) { return; }

        _handle.Completed -= _completedCallback;
        Addressables.Release(_handle);
        _handle = default(AsyncOperationHandle<T>);
    }
}
