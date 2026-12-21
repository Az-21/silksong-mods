namespace Az21.Silksong.Shared.Unity;

/// <summary>Represents the action to take when ensuring a lazy asset slot is populated.</summary>
public enum AssetLoadAction
{
    /// <summary>No load action should be taken.</summary>
    None,

    /// <summary>Start an asynchronous Addressables load for the asset.</summary>
    StartAddressablesLoad,
}
