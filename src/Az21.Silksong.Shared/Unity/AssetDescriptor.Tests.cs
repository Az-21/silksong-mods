namespace Az21.Silksong.Shared.Unity.Tests;

public sealed class AssetDescriptorTests
{
    [Test]
    public async Task Constructor_WithValidNameAndAddress_SetsPropertiesAndEquality()
    {
        AssetDescriptor first = new("Silk_Recharge_glow", "Assets/Silk_Recharge_glow.prefab");
        AssetDescriptor second = new("Silk_Recharge_glow", "Assets/Silk_Recharge_glow.prefab");
        AssetDescriptor different = new("Other_Glow", "Assets/Other_Glow.prefab");

        await Assert.That(first.Name).IsEqualTo("Silk_Recharge_glow");
        await Assert.That(first.Address).IsEqualTo("Assets/Silk_Recharge_glow.prefab");
        await Assert.That(first == second).IsTrue();
        await Assert.That(first.GetHashCode()).IsEqualTo(second.GetHashCode());
        await Assert.That(first != different).IsTrue();
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    public async Task Constructor_WithBlankName_ThrowsArgumentException(string? name)
    {
        ArgumentException? exception = await Assert.That(() => new AssetDescriptor(name!, "Assets/Clip.wav"))
            .Throws<ArgumentException>();

        await Assert.That(exception?.ParamName).IsEqualTo("name");
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    public async Task Constructor_WithBlankAddress_ThrowsArgumentException(string? address)
    {
        ArgumentException? exception = await Assert.That(() => new AssetDescriptor("Clip", address!))
            .Throws<ArgumentException>();

        await Assert.That(exception?.ParamName).IsEqualTo("address");
    }
}
