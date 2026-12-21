using BepInEx.Logging;

namespace Az21.Silksong.Shared.Logging.Tests;

public sealed class ManualLogSourceExtensionsTests
{
    [Test]
    public async Task Logs_info_loaded_message()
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
    public async Task Throws_when_logger_is_null()
    {
        ManualLogSource? logger = null;

        ArgumentNullException? exception = Assert.Throws<ArgumentNullException>(() =>
            logger!.LogLoaded("Example Mod", "1.0.0")
        );

        await Assert.That(exception?.ParamName).IsEqualTo("logger");
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("\t\r\n")]
    public async Task Throws_when_name_is_null_or_whitespace(string? name)
    {
        using ManualLogSource logger = new("TestSource");

        ArgumentException? exception = Assert.Throws<ArgumentException>(() => logger.LogLoaded(name!, "1.0.0"));

        await Assert.That(exception?.ParamName).IsEqualTo("name");
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("\t\r\n")]
    public async Task Throws_when_version_is_null_or_whitespace(string? version)
    {
        using ManualLogSource logger = new("TestSource");

        ArgumentException? exception = Assert.Throws<ArgumentException>(() =>
            logger.LogLoaded("Example Mod", version!)
        );

        await Assert.That(exception?.ParamName).IsEqualTo("version");
    }
}
