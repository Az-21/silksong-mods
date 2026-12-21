using System;

namespace Az21.Silksong.Shared.Unity;

/// <summary>Describes the state update and handle ownership actions after an Addressables load completes.</summary>
public readonly struct AssetLoadCompletionDecision : IEquatable<AssetLoadCompletionDecision>
{
    /// <summary>Initializes a completion decision.</summary>
    /// <param name="shouldStoreResult">Whether the loaded asset reference should be cached.</param>
    /// <param name="shouldReleaseHandle">Whether the completed handle should be released immediately.</param>
    /// <param name="nextState">The resulting load state for the slot.</param>
    public AssetLoadCompletionDecision(bool shouldStoreResult, bool shouldReleaseHandle, AssetLoadState nextState)
    {
        ShouldStoreResult = shouldStoreResult;
        ShouldReleaseHandle = shouldReleaseHandle;
        NextState = nextState;
    }

    /// <summary>Gets a value indicating whether the loaded asset reference should be cached.</summary>
    public bool ShouldStoreResult { get; }

    /// <summary>Gets a value indicating whether the completed handle should be released immediately.</summary>
    public bool ShouldReleaseHandle { get; }

    /// <summary>Gets the resulting load state for the slot.</summary>
    public AssetLoadState NextState { get; }

    /// <inheritdoc />
    public bool Equals(AssetLoadCompletionDecision other) =>
        ShouldStoreResult == other.ShouldStoreResult
        && ShouldReleaseHandle == other.ShouldReleaseHandle
        && NextState == other.NextState;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is AssetLoadCompletionDecision other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(ShouldStoreResult, ShouldReleaseHandle, NextState);

    /// <summary>Returns <see langword="true" /> when both decisions are equal.</summary>
    public static bool operator ==(AssetLoadCompletionDecision left, AssetLoadCompletionDecision right) =>
        left.Equals(right);

    /// <summary>Returns <see langword="true" /> when both decisions differ.</summary>
    public static bool operator !=(AssetLoadCompletionDecision left, AssetLoadCompletionDecision right) =>
        !left.Equals(right);
}
