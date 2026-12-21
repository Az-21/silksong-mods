namespace Az21.Silksong.Shared.Tests;

public sealed class GuardTests
{
    [Test]
    public async Task NotNullOrWhiteSpace_WithValidString_ReturnsSameValue()
    {
        string result = Guard.NotNullOrWhiteSpace("Silk", "assetName", "Asset name");

        await Assert.That(result).IsEqualTo("Silk");
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("\t\r\n")]
    public async Task NotNullOrWhiteSpace_WithBlankString_ThrowsArgumentExceptionWithConsistentMessage(string? value)
    {
        ArgumentException? exception = await Assert
            .That(() => Guard.NotNullOrWhiteSpace(value, "assetName", "Asset name"))
            .Throws<ArgumentException>();

        await Assert.That(exception?.ParamName).IsEqualTo("assetName");
        await Assert.That(exception?.Message).StartsWith("Asset name must not be null or whitespace.");
    }
}
