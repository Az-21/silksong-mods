namespace Az21.Silksong.Shared.Unity;

/// <summary>Represents the lifecycle state of a lazily resolved Unity or Addressables asset.</summary>
public enum AssetLoadState
{
    /// <summary>No load has started and no asset is currently held.</summary>
    Unloaded,

    /// <summary>An asynchronous Addressables load is in flight.</summary>
    Loading,

    /// <summary>An asset reference has been resolved.</summary>
    Loaded,

    /// <summary>The most recent Addressables load attempt failed and will not retry automatically.</summary>
    Failed,
}
