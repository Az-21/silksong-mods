using System;

namespace Az21.Silksong.Shared.Unity;

/// <summary>Provides pure state transition rules for lazily loaded Addressables asset slots.</summary>
public static class AssetLoadPolicy
{
    /// <summary>Determines whether ensuring an asset slot should start an Addressables load.</summary>
    /// <param name="state">Current slot lifecycle state.</param>
    /// <param name="hasLiveAsset">Whether the slot currently references a non-destroyed Unity asset.</param>
    /// <param name="hasValidHandle">Whether the slot currently owns a valid Addressables handle.</param>
    /// <returns>The action the slot should take.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="state" /> is not a defined <see cref="AssetLoadState" /> value.</exception>
    public static AssetLoadAction EvaluateEnsure(AssetLoadState state, bool hasLiveAsset, bool hasValidHandle)
    {
        if (hasLiveAsset) { return AssetLoadAction.None; }

        return state switch
        {
            AssetLoadState.Unloaded => AssetLoadAction.StartAddressablesLoad,
            AssetLoadState.Loading => hasValidHandle ? AssetLoadAction.None : AssetLoadAction.StartAddressablesLoad,
            // If a seeded non-Addressables asset was unloaded by Unity, pin it via Addressables once.
            AssetLoadState.Loaded => hasValidHandle ? AssetLoadAction.None : AssetLoadAction.StartAddressablesLoad,
            AssetLoadState.Failed => AssetLoadAction.None,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unexpected asset load state."),
        };
    }

    /// <summary>Determines how to handle completion of an Addressables load operation.</summary>
    /// <param name="isDisposed">Whether the owning slot has already been disposed.</param>
    /// <param name="succeeded">Whether the Addressables operation reported success.</param>
    /// <param name="hasResult">Whether the completed operation produced a live non-null asset.</param>
    /// <returns>The storage, release, and next-state actions to apply.</returns>
    public static AssetLoadCompletionDecision EvaluateCompletion(bool isDisposed, bool succeeded, bool hasResult)
    {
        if (isDisposed) { return new(false, false, AssetLoadState.Unloaded); }

        if (succeeded && hasResult) { return new(true, false, AssetLoadState.Loaded); }

        return new(false, true, AssetLoadState.Failed);
    }
}
