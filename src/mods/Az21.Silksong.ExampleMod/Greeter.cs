namespace Az21.Silksong.ExampleMod;

internal static class Greeter
{
    /// <summary>Formats a trimmed greeting for <paramref name="name" />, falling back to a default greeting when <paramref name="name" /> is <see langword="null" /> or whitespace.</summary>
    public static string FormatGreeting(string? name) =>
        string.IsNullOrWhiteSpace(name) ? "Hello, traveller!" : $"Hello, {name.Trim()}!";
}
