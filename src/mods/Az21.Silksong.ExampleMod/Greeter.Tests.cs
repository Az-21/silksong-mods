namespace Az21.Silksong.ExampleMod.Tests;

public sealed class GreeterTests
{
    [Test]
    [Arguments("Hornet", "Hello, Hornet!")]
    [Arguments("  Hornet ", "Hello, Hornet!")]
    [Arguments("  Quirrel the Scholar  ", "Hello, Quirrel the Scholar!")]
    public async Task Greets_by_name(string name, string expected) =>
        await Assert.That(Greeter.FormatGreeting(name)).IsEqualTo(expected);

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("\t\r\n")]
    public async Task Falls_back_when_name_is_blank(string? name) =>
        await Assert.That(Greeter.FormatGreeting(name)).IsEqualTo("Hello, traveller!");
}
