namespace Az21.Silksong.Shared.Numerics.Tests;

public sealed class MathUtilitiesTests
{
    [Test]
    [Arguments(5f, 0f, 10f, 0f, 100f, 50f)]
    [Arguments(-5f, 0f, 10f, 0f, 100f, 0f)]
    [Arguments(15f, 0f, 10f, 0f, 100f, 100f)]
    [Arguments(1f, 1f, 1f, 7f, 9f, 7f)]
    public async Task Remap_maps_and_clamps(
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
    public async Task Remap_preserves_exact_endpoints(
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
    public async Task Remap_supports_inverted_input_range(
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
    public async Task Remap_supports_inverted_output_range(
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
    public async Task Remap_supports_inverted_input_and_output_ranges(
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
    public async Task Remap_handles_negative_and_collapsed_output_ranges(
        float value,
        float inMin,
        float inMax,
        float outMin,
        float outMax,
        float expected
    ) =>
        await Assert.That(MathUtilities.Remap(value, inMin, inMax, outMin, outMax)).IsEqualTo(expected);

    [Test]
    public async Task Remap_preserves_nan_input() =>
        await Assert.That(float.IsNaN(MathUtilities.Remap(float.NaN, 0f, 10f, 0f, 100f))).IsTrue();
}
