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
}
