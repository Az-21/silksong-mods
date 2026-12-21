namespace Az21.Silksong.ExampleMod;

internal static class Greeter
{
    private const string DefaultGreeting = "Hello, traveller!";

    /// <summary>Formats a trimmed greeting for <paramref name="name" />, falling back to a default greeting when <paramref name="name" /> is <see langword="null" /> or whitespace.</summary>
    public static string FormatGreeting(string? name) =>
        string.IsNullOrWhiteSpace(name) ? DefaultGreeting : $"Hello, {name.Trim()}!";
}
