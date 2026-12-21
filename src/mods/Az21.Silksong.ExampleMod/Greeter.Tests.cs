namespace Az21.Silksong.ExampleMod.Tests;

public sealed class GreeterTests
{
    [Test]
    [Arguments("Hornet", "Hello, Hornet!")]
    [Arguments("  Hornet ", "Hello, Hornet!")]
    [Arguments("  Quirrel the Scholar  ", "Hello, Quirrel the Scholar!")]
    public async Task FormatGreeting_WithName_ReturnsGreeting(string name, string expected) =>
        await Assert.That(Greeter.FormatGreeting(name)).IsEqualTo(expected);

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("\t\r\n")]
    public async Task FormatGreeting_WithBlankName_ReturnsFallbackGreeting(string? name) =>
        await Assert.That(Greeter.FormatGreeting(name)).IsEqualTo("Hello, traveller!");
}
