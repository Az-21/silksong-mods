using BepInEx.Logging;

namespace Az21.Silksong.Shared.Logging.Tests;

public sealed class ManualLogSourceExtensionsTests
{
    [Test]
    public async Task LogLoaded_WithValidArguments_LogsInfoMessage()
    {
        using ManualLogSource logger = new("TestSource");
        List<LogEventArgs> events = [];
        void OnLogEvent(object? sender, LogEventArgs args) => events.Add(args);

        logger.LogEvent += OnLogEvent;
        try { logger.LogLoaded("Example Mod", "1.2.3"); }
        finally { logger.LogEvent -= OnLogEvent; }

        await Assert.That(events.Count).IsEqualTo(1);
        await Assert.That(events[0].Level).IsEqualTo(LogLevel.Info);
        await Assert.That(events[0].Data?.ToString()).IsEqualTo("Example Mod v1.2.3 loaded");
        await Assert.That(events[0].Source).IsSameReferenceAs(logger);
    }

    [Test]
    public async Task LogLoaded_WithNullLogger_ThrowsArgumentNullException()
    {
        ManualLogSource? logger = null;

        ArgumentNullException? exception = await Assert.That(() => logger!.LogLoaded("Example Mod", "1.0.0"))
            .Throws<ArgumentNullException>();

        await Assert.That(exception?.ParamName).IsEqualTo("logger");
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("\t\r\n")]
    public async Task LogLoaded_WithNullOrWhitespaceName_ThrowsArgumentException(string? name)
    {
        using ManualLogSource logger = new("TestSource");

        ArgumentException? exception = await Assert.That(() => logger.LogLoaded(name!, "1.0.0"))
            .Throws<ArgumentException>();

        await Assert.That(exception?.ParamName).IsEqualTo("name");
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("\t\r\n")]
    public async Task LogLoaded_WithNullOrWhitespaceVersion_ThrowsArgumentException(string? version)
    {
        using ManualLogSource logger = new("TestSource");

        ArgumentException? exception = await Assert.That(() => logger.LogLoaded("Example Mod", version!))
            .Throws<ArgumentException>();

        await Assert.That(exception?.ParamName).IsEqualTo("version");
    }
}
