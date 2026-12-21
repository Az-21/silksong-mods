using System;

namespace Az21.Silksong.NeedolinSilkRefill.Patch;

/// <summary>Identifies PlayMaker states used by the Needolin silk drain loop.</summary>
internal static class NeedolinStateMatcher
{
    private const string PlayNeedolinStateName = "Play Needolin";
    private const string FirstChunkStateName = "Next Chunk?";
    private const string SecondChunkStateName = "Next Chunk? 2";

    /// <summary>Returns <see langword="true" /> when <paramref name="stateName" /> matches a Needolin silk drain state.</summary>
    internal static bool IsDrainState(string? stateName) =>
        string.Equals(stateName, FirstChunkStateName, StringComparison.Ordinal)
        || string.Equals(stateName, SecondChunkStateName, StringComparison.Ordinal);

    /// <summary>Returns <see langword="true" /> when <paramref name="stateName" /> matches the Needolin active state.</summary>
    internal static bool IsPlayNeedolinState(string? stateName) =>
        string.Equals(stateName, PlayNeedolinStateName, StringComparison.Ordinal);

    /// <summary>Determines whether a PlayMaker <c>TakeSilkV2</c> action represents a Needolin silk drain that should be suppressed.</summary>
    internal static bool IsDrainTarget(
        bool isActiveUse,
        bool isHeroOwner,
        string? stateName,
        bool hasPlayNeedolinState
    ) =>
        isActiveUse && isHeroOwner && hasPlayNeedolinState && IsDrainState(stateName);
}
