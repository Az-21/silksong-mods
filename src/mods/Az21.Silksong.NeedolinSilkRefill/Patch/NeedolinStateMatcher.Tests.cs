namespace Az21.Silksong.NeedolinSilkRefill.Patch.Tests;

public sealed class NeedolinStateMatcherTests
{
    [Test]
    [Arguments("Next Chunk?", true)]
    [Arguments("Next Chunk? 2", true)]
    [Arguments("Play Needolin", false)]
    [Arguments("next chunk?", false)]
    [Arguments(null, false)]
    [Arguments("", false)]
    public async Task IsDrainState_WithStateName_MatchesExactDrainStates(string? stateName, bool expected)
    {
        bool actual = NeedolinStateMatcher.IsDrainState(stateName);
        await Assert.That(actual).IsEqualTo(expected);
    }

    [Test]
    [Arguments("Play Needolin", true)]
    [Arguments("play needolin", false)]
    [Arguments("Next Chunk?", false)]
    [Arguments(null, false)]
    public async Task IsPlayNeedolinState_WithStateName_MatchesExactStateName(string? stateName, bool expected)
    {
        bool actual = NeedolinStateMatcher.IsPlayNeedolinState(stateName);
        await Assert.That(actual).IsEqualTo(expected);
    }

    [Test]
    [Arguments(true, true, "Next Chunk?", true, true)]
    [Arguments(true, true, "Next Chunk? 2", true, true)]
    [Arguments(false, true, "Next Chunk?", true, false)]
    [Arguments(true, false, "Next Chunk?", true, false)]
    [Arguments(true, true, "Next Chunk?", false, false)]
    [Arguments(true, true, "Play Needolin", true, false)]
    public async Task IsDrainTarget_WithActionMetadata_RequiresHeroNeedolinDrainContext(
        bool isActiveUse,
        bool isHeroOwner,
        string? stateName,
        bool hasPlayNeedolinState,
        bool expected
    )
    {
        bool actual = NeedolinStateMatcher.IsDrainTarget(isActiveUse, isHeroOwner, stateName, hasPlayNeedolinState);
        await Assert.That(actual).IsEqualTo(expected);
    }
}
