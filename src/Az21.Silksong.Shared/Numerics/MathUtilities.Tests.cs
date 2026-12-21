namespace Az21.Silksong.Shared.Numerics.Tests;

public sealed class MathUtilitiesTests
{
    [Test]
    [Arguments(5f, 0f, 10f, 0f, 100f, 50f)]
    [Arguments(-5f, 0f, 10f, 0f, 100f, 0f)]
    [Arguments(15f, 0f, 10f, 0f, 100f, 100f)]
    [Arguments(1f, 1f, 1f, 7f, 9f, 7f)]
    public async Task Remap_WithinAndOutsideRange_MapsAndClamps(
        float value,
        float inMin,
        float inMax,
        float outMin,
        float outMax,
        float expected
    ) =>
        await Assert.That(MathUtilities.Remap(value, inMin, inMax, outMin, outMax)).IsEqualTo(expected);

    [Test]
    [Arguments(0f, 0f, 10f, 20f, 40f, 20f)]
    [Arguments(10f, 0f, 10f, 20f, 40f, 40f)]
    [Arguments(0.3f, 0.1f, 0.3f, 1.0f, 1e7f, 1e7f)]
    [Arguments(0.1f, 0.1f, 0.3f, 1.0f, 1e7f, 1.0f)]
    public async Task Remap_AtEndpoints_PreservesExactEndpoints(
        float value,
        float inMin,
        float inMax,
        float outMin,
        float outMax,
        float expected
    ) =>
        await Assert.That(MathUtilities.Remap(value, inMin, inMax, outMin, outMax)).IsEqualTo(expected);

    [Test]
    [Arguments(2f, 10f, 0f, 0f, 100f, 80f)]
    [Arguments(-5f, 10f, 0f, 0f, 100f, 100f)]
    [Arguments(15f, 10f, 0f, 0f, 100f, 0f)]
    public async Task Remap_WithInvertedInputRange_MapsAndClamps(
        float value,
        float inMin,
        float inMax,
        float outMin,
        float outMax,
        float expected
    ) =>
        await Assert.That(MathUtilities.Remap(value, inMin, inMax, outMin, outMax)).IsEqualTo(expected);

    [Test]
    [Arguments(2f, 0f, 10f, 100f, 0f, 80f)]
    [Arguments(-5f, 0f, 10f, 100f, 0f, 100f)]
    [Arguments(15f, 0f, 10f, 100f, 0f, 0f)]
    public async Task Remap_WithInvertedOutputRange_MapsAndClamps(
        float value,
        float inMin,
        float inMax,
        float outMin,
        float outMax,
        float expected
    ) =>
        await Assert.That(MathUtilities.Remap(value, inMin, inMax, outMin, outMax)).IsEqualTo(expected);

    [Test]
    [Arguments(2f, 10f, 0f, 100f, 0f, 20f)]
    [Arguments(-5f, 10f, 0f, 100f, 0f, 0f)]
    [Arguments(15f, 10f, 0f, 100f, 0f, 100f)]
    public async Task Remap_WithInvertedInputAndOutputRanges_MapsAndClamps(
        float value,
        float inMin,
        float inMax,
        float outMin,
        float outMax,
        float expected
    ) =>
        await Assert.That(MathUtilities.Remap(value, inMin, inMax, outMin, outMax)).IsEqualTo(expected);

    [Test]
    [Arguments(0f, -10f, 10f, -5f, 5f, 0f)]
    [Arguments(-5f, -10f, 10f, -5f, 5f, -2.5f)]
    [Arguments(5f, 0f, 10f, 4f, 4f, 4f)]
    public async Task Remap_WithNegativeAndCollapsedOutputRanges_ReturnsExpectedValue(
        float value,
        float inMin,
        float inMax,
        float outMin,
        float outMax,
        float expected
    ) =>
        await Assert.That(MathUtilities.Remap(value, inMin, inMax, outMin, outMax)).IsEqualTo(expected);

    [Test]
    public async Task Remap_WithExtremeInputRange_DoesNotOverflowToNaN()
    {
        float actual = MathUtilities.Remap(0f, -float.MaxValue, float.MaxValue, 0f, 100f);

        await Assert.That(actual).IsEqualTo(50f).Within(0.001f);
    }

    [Test]
    public async Task Remap_WithNaNInput_PreservesNaN() =>
        await Assert.That(float.IsNaN(MathUtilities.Remap(float.NaN, 0f, 10f, 0f, 100f))).IsTrue();

    [Test]
    public async Task Remap_WithNaNAndCollapsedInputRange_PreservesNaN() =>
        await Assert.That(float.IsNaN(MathUtilities.Remap(float.NaN, 5f, 5f, 0f, 100f))).IsTrue();

    [Test]
    [Arguments(float.NaN, 0f)]
    [Arguments(float.NegativeInfinity, 0f)]
    [Arguments(-0.5f, 0f)]
    [Arguments(0f, 0f)]
    [Arguments(0.4f, 0.4f)]
    [Arguments(1f, 1f)]
    [Arguments(1.5f, 1f)]
    [Arguments(float.PositiveInfinity, 1f)]
    public async Task Clamp01_WithBoundaryAndNonFiniteInputs_ClampsSafely(float value, float expected) =>
        await Assert.That(MathUtilities.Clamp01(value)).IsEqualTo(expected);
}
