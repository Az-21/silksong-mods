using System;

namespace Az21.Silksong.Shared.Audio;

/// <summary>Selects clip indices or slot identifiers while avoiding repeating the immediately preceding choice when more than one option is available.</summary>
public sealed class ClipCycleSelector
{
    /// <summary>Sentinel returned when no clip index or slot identifier is available or selected.</summary>
    public const int NoSelection = -1;

    private int _lastSelection = NoSelection;

    /// <summary>Selects an index in [0, <paramref name="count" />) using <paramref name="nextRandom" /> without repeating <paramref name="previousIndex" /> when <paramref name="count" /> exceeds 1.</summary>
    /// <param name="count">Total number of available items.</param>
    /// <param name="previousIndex">Previously selected index, or a value outside [0, <paramref name="count" />) when none applies.</param>
    /// <param name="nextRandom">Random generator delegate returning values in [0, maxExclusive).</param>
    /// <returns>The selected index, or <see cref="NoSelection" /> when <paramref name="count" /> is less than or equal to zero.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="nextRandom" /> is <see langword="null" />.</exception>
    public static int SelectNextIndex(int count, int previousIndex, Func<int, int> nextRandom)
    {
        if (nextRandom is null) { throw new ArgumentNullException(nameof(nextRandom)); }

        if (count <= 0) { return NoSelection; }

        if (count == 1) { return 0; }

        if (previousIndex < 0 || previousIndex >= count) { return nextRandom(count); }

        int offset = nextRandom(count - 1);
        return offset >= previousIndex ? offset + 1 : offset;
    }

    /// <summary>Selects a slot identifier from <paramref name="availableSlots" /> using <paramref name="nextRandom" /> without repeating <paramref name="previousSlot" /> when more than one slot is available.</summary>
    /// <param name="availableSlots">Stable slot identifiers currently eligible for selection.</param>
    /// <param name="previousSlot">Previously selected slot identifier, or <see cref="NoSelection" /> when none applies.</param>
    /// <param name="nextRandom">Random generator delegate returning values in [0, maxExclusive).</param>
    /// <returns>The selected slot identifier from <paramref name="availableSlots" />, or <see cref="NoSelection" /> when <paramref name="availableSlots" /> is empty.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="nextRandom" /> is <see langword="null" />.</exception>
    public static int SelectNextSlot(ReadOnlySpan<int> availableSlots, int previousSlot, Func<int, int> nextRandom)
    {
        if (nextRandom is null) { throw new ArgumentNullException(nameof(nextRandom)); }

        if (availableSlots.IsEmpty) { return NoSelection; }

        if (availableSlots.Length == 1) { return availableSlots[0]; }

        int previousPosition = NoSelection;
        for (int i = 0; i < availableSlots.Length; i++)
        {
            if (availableSlots[i] == previousSlot)
            {
                previousPosition = i;
                break;
            }
        }

        int selectedPosition = SelectNextIndex(availableSlots.Length, previousPosition, nextRandom);
        return availableSlots[selectedPosition];
    }

    /// <summary>Selects the next index in [0, <paramref name="count" />) using <paramref name="nextRandom" /> and remembers it as the previous selection.</summary>
    /// <param name="count">Total number of available items.</param>
    /// <param name="nextRandom">Random generator delegate returning values in [0, maxExclusive).</param>
    /// <returns>The selected index, or <c>-1</c> when <paramref name="count" /> is less than or equal to zero.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="nextRandom" /> is <see langword="null" />.</exception>
    public int SelectNext(int count, Func<int, int> nextRandom)
    {
        int selected = SelectNextIndex(count, _lastSelection, nextRandom);
        if (selected >= 0) { _lastSelection = selected; }

        return selected;
    }

    /// <summary>Selects the next slot identifier from <paramref name="availableSlots" /> using <paramref name="nextRandom" /> and remembers it across dynamic slot availability changes.</summary>
    /// <param name="availableSlots">Stable slot identifiers currently eligible for selection.</param>
    /// <param name="nextRandom">Random generator delegate returning values in [0, maxExclusive).</param>
    /// <returns>The selected slot identifier from <paramref name="availableSlots" />, or <c>-1</c> when <paramref name="availableSlots" /> is empty.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="nextRandom" /> is <see langword="null" />.</exception>
    public int SelectNextSlot(ReadOnlySpan<int> availableSlots, Func<int, int> nextRandom)
    {
        int selected = SelectNextSlot(availableSlots, _lastSelection, nextRandom);
        if (selected >= 0) { _lastSelection = selected; }

        return selected;
    }

    /// <summary>Clears the remembered previous selection.</summary>
    public void Reset() => _lastSelection = NoSelection;
}
