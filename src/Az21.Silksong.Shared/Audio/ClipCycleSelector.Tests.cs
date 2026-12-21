namespace Az21.Silksong.Shared.Audio.Tests;

public sealed class ClipCycleSelectorTests
{
    [Test]
    public async Task SelectNextIndex_WithNonPositiveCount_ReturnsNoSelection()
    {
        await Assert.That(ClipCycleSelector.SelectNextIndex(0, ClipCycleSelector.NoSelection, _ => 0))
            .IsEqualTo(ClipCycleSelector.NoSelection);
        await Assert.That(ClipCycleSelector.SelectNextIndex(-2, 0, _ => 0)).IsEqualTo(ClipCycleSelector.NoSelection);
    }

    [Test]
    public async Task SelectNextIndex_WithSingleClip_AlwaysReturnsZero()
    {
        await Assert.That(ClipCycleSelector.SelectNextIndex(1, ClipCycleSelector.NoSelection, _ => 0)).IsEqualTo(0);
        await Assert.That(ClipCycleSelector.SelectNextIndex(1, 0, _ => 0)).IsEqualTo(0);
    }

    [Test]
    public async Task SelectNext_WithTwoClips_AlternatesWithoutRepeating()
    {
        ClipCycleSelector selector = new();

        int first = selector.SelectNext(2, _ => 0);
        int second = selector.SelectNext(2, _ => 0);
        int third = selector.SelectNext(2, _ => 0);

        await Assert.That(first).IsEqualTo(0);
        await Assert.That(second).IsEqualTo(1);
        await Assert.That(third).IsEqualTo(0);
    }

    [Test]
    public async Task SelectNext_WithThreeClips_SkipsPreviousIndex()
    {
        ClipCycleSelector selector = new();

        int first = selector.SelectNext(3, _ => 1);
        int secondLow = selector.SelectNext(3, _ => 0);
        int thirdHigh = selector.SelectNext(3, _ => 1);

        await Assert.That(first).IsEqualTo(1);
        await Assert.That(secondLow).IsEqualTo(0);
        await Assert.That(thirdHigh).IsEqualTo(2);
    }

    [Test]
    public async Task SelectNext_WhenCountShrinksPastLastIndex_UsesFullRangeAgain()
    {
        ClipCycleSelector selector = new();
        int observedUpperBound = -1;

        _ = selector.SelectNext(3, _ => 2);
        int next = selector.SelectNext(
            2,
            upper =>
            {
                observedUpperBound = upper;
                return 1;
            }
        );

        await Assert.That(observedUpperBound).IsEqualTo(2);
        await Assert.That(next).IsEqualTo(1);
    }

    [Test]
    public async Task SelectNextSlot_WhenEarlierSlotLoadsLater_AvoidsRepeatingPreviousSlot()
    {
        ClipCycleSelector selector = new();

        int first = selector.SelectNextSlot([1], _ => 0);
        int second = selector.SelectNextSlot([0, 1], _ => 0);

        await Assert.That(first).IsEqualTo(1);
        await Assert.That(second).IsEqualTo(0);
    }

    [Test]
    public async Task SelectNextSlot_WithEmptySlots_ReturnsNoSelection() =>
        await Assert.That(ClipCycleSelector.SelectNextSlot([], 1, _ => 0)).IsEqualTo(ClipCycleSelector.NoSelection);

    [Test]
    public async Task Reset_AfterSelection_ClearsLastSelection()
    {
        ClipCycleSelector selector = new();
        _ = selector.SelectNext(2, _ => 0);

        selector.Reset();
        int next = selector.SelectNext(2, _ => 0);

        await Assert.That(next).IsEqualTo(0);
    }

    [Test]
    public async Task SelectNext_WithNullGenerator_ThrowsArgumentNullException()
    {
        ClipCycleSelector selector = new();

        ArgumentNullException? exception = await Assert.That(() => selector.SelectNext(2, null!))
            .Throws<ArgumentNullException>();

        await Assert.That(exception?.ParamName).IsEqualTo("nextRandom");
    }

    [Test]
    public async Task SelectNextSlot_WithNullGenerator_ThrowsArgumentNullException()
    {
        ArgumentNullException? exception = await Assert.That(() => ClipCycleSelector.SelectNextSlot([0, 1], -1, null!))
            .Throws<ArgumentNullException>();

        await Assert.That(exception?.ParamName).IsEqualTo("nextRandom");
    }
}
