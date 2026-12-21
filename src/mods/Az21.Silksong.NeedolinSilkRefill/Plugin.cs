using System;
using System.Diagnostics.CodeAnalysis;

using Az21.Silksong.NeedolinSilkRefill.Effect;
using Az21.Silksong.NeedolinSilkRefill.Patch;
using Az21.Silksong.NeedolinSilkRefill.Refill;
using Az21.Silksong.Shared;
using Az21.Silksong.Shared.Logging;

using BepInEx;
using BepInEx.Configuration;

using HarmonyLib;

using UnityEngine;

namespace Az21.Silksong.NeedolinSilkRefill;

/// <summary>Entry point for the Needolin Silk Refill mod; suppresses Needolin silk chunk drain and reproduces vanilla Sylphsong (<c>Eva Heal</c>) refill behavior while performing.</summary>
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInProcess(GameConstants.ProcessName)]
[SuppressMessage(
    "Design",
    "CA1001:Types that own disposable fields should be disposable",
    Justification = "Unity controls BaseUnityPlugin lifetime and invokes OnDestroy for deterministic cleanup."
)]
public sealed class Plugin : BaseUnityPlugin
{
    private const string ConfigSectionGeneral = "General";
    private const string ConfigKeySecondsPerSilkChunk = "SecondsPerSilkChunk";

    private const string ConfigDescriptionSecondsPerSilkChunk
        = "Wait time in seconds between each silk chunk regenerated while playing the Needolin (0.0 disables refill while still preventing drain; active range: 0.0625 to 5.0). Default: 0.26 (matches vanilla Sylphsong bench heal).";

    private const int SpoolRegenActiveAmount = 1;
    private const int SpoolRegenStoppedAmount = 0;

    private FocusReadyAudioPlayer? _focusReadyAudioPlayer;
    private Harmony? _harmony;
    private double _intervalSeconds;
    private bool _isNormalizingConfig;
    private bool _isShowingSpoolRefill;
    private ConfigEntry<string>? _secondsPerSilkChunkConfig;
    private SylphsongGlowController? _sylphsongGlow;
    private RefillTimerState _timer = RefillTimerState.Initial;

    private void Awake()
    {
        // Bind as string because BepInEx serializes double values without trailing decimals (e.g. 1 instead of 1.0).
        ConfigEntry<string> secondsPerSilkChunkConfig = Config.Bind(
            ConfigSectionGeneral,
            ConfigKeySecondsPerSilkChunk,
            SilkRefillCalculator.FormatSeconds(SilkRefillCalculator.DefaultIntervalSeconds),
            ConfigDescriptionSecondsPerSilkChunk
        );
        _secondsPerSilkChunkConfig = secondsPerSilkChunkConfig;
        double initialInterval = ResolveAndLogInterval(secondsPerSilkChunkConfig);
        secondsPerSilkChunkConfig.SettingChanged += OnSecondsPerSilkChunkChanged;

        Harmony harmony = new(MyPluginInfo.PLUGIN_GUID);
        harmony.PatchAll(typeof(TakeSilkV2Patch));
        _harmony = harmony;

        _intervalSeconds = initialInterval;
        _focusReadyAudioPlayer = new(Logger);
        _sylphsongGlow = new(Logger);

        Logger.LogLoaded(MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION);
        LogInterval(initialInterval, false);
    }

    private void Update()
    {
        HeroController? hero = HeroPerformanceRegion.IsPerforming ? HeroController.SilentInstance : null;
        PlayerData? playerData = hero != null ? hero.playerData : null;
        if (hero == null || playerData is null)
        {
            StopRefill(RefillVisualState.Stopped);
            return;
        }

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f) { return; }

        int currentSilkMax = playerData.CurrentSilkMax;
        if (StopIfNotRefilling(playerData.silk, currentSilkMax)) { return; }

        _sylphsongGlow?.Show(hero.transform);
        SetSpoolRefill(true);

        SilkRefillTickResult tick = SilkRefillCalculator.ComputeTick(
            _timer,
            deltaTime,
            _intervalSeconds,
            playerData.silk,
            currentSilkMax
        );
        _timer = tick.NextTimer;

        if (tick.GrantedSilk > 0)
        {
            // Match Eva Heal's Give Silk state: AddSilk(amount, false) and PlayAudioEvent('focus_ready').
            // AddSilk calls ResetSilkRegen(), which clears SilkSpool's regen chunk internally.
            hero.AddSilk(tick.GrantedSilk, false);
            _isShowingSpoolRefill = false;
            _focusReadyAudioPlayer?.Play(hero.transform.position);
            if (!StopIfNotRefilling(playerData.silk, playerData.CurrentSilkMax)) { SetSpoolRefill(true); }
        }
    }

    private void OnDestroy()
    {
        if (_secondsPerSilkChunkConfig is not null)
        {
            _secondsPerSilkChunkConfig.SettingChanged -= OnSecondsPerSilkChunkChanged;
            _secondsPerSilkChunkConfig = null;
        }

        SetSpoolRefill(false);
        _sylphsongGlow?.Dispose();
        _sylphsongGlow = null;
        _harmony?.UnpatchSelf();
        _harmony = null;
        _focusReadyAudioPlayer = null;
        _timer = RefillTimerState.Initial;
    }

    private void OnSecondsPerSilkChunkChanged(object sender, EventArgs args)
    {
        if (_isNormalizingConfig || _secondsPerSilkChunkConfig is null) { return; }

        double updatedInterval = ResolveAndLogInterval(_secondsPerSilkChunkConfig);
        _intervalSeconds = updatedInterval;
        if (updatedInterval == SilkRefillCalculator.DisabledIntervalSeconds) { StopRefill(RefillVisualState.Stopped); }

        LogInterval(updatedInterval, true);
    }

    private double ResolveAndLogInterval(ConfigEntry<string> entry)
    {
        string rawValue = entry.Value;
        RefillIntervalResolution resolution = SilkRefillCalculator.ParseInterval(rawValue);
        string? warning = SilkRefillCalculator.FormatAdjustmentWarning(
            ConfigKeySecondsPerSilkChunk,
            rawValue,
            resolution
        );
        if (warning is not null) { Logger.LogWarning(warning); }

        string formatted = SilkRefillCalculator.FormatSeconds(resolution.IntervalSeconds);
        if (!string.Equals(rawValue, formatted, StringComparison.Ordinal))
        {
            _isNormalizingConfig = true;
            try { entry.Value = formatted; }
            finally { _isNormalizingConfig = false; }
        }

        return resolution.IntervalSeconds;
    }

    private void LogInterval(double intervalSeconds, bool isUpdate)
    {
        string prefix = isUpdate ? "Updated silk chunk refill interval" : "Silk chunk refill interval";
        if (intervalSeconds == SilkRefillCalculator.DisabledIntervalSeconds)
        {
            Logger.LogInfo($"{prefix}: disabled (drain prevention only).");
            return;
        }

        Logger.LogInfo($"{prefix}: {SilkRefillCalculator.FormatSeconds(intervalSeconds)}s per chunk.");
    }

    private bool StopIfNotRefilling(int currentSilk, int currentSilkMax)
    {
        RefillVisualState state = SilkRefillCalculator.ComputeVisualState(
            currentSilk,
            currentSilkMax,
            _intervalSeconds
        );
        if (state == RefillVisualState.Refilling) { return false; }

        StopRefill(state);
        return true;
    }

    private void StopRefill(RefillVisualState state)
    {
        _timer = RefillTimerState.Initial;
        SetSpoolRefill(false);
        if (state == RefillVisualState.ReachedCap)
        {
            _sylphsongGlow?.HideAtCap();
            return;
        }

        _sylphsongGlow?.Hide();
    }

    private void SetSpoolRefill(bool active)
    {
        if (_isShowingSpoolRefill == active) { return; }

        SilkSpool? spool = SilkSpool.Instance;
        if (active)
        {
            if (spool == null) { return; }

            spool.SetRegen(SpoolRegenActiveAmount, false);
            _isShowingSpoolRefill = true;
            return;
        }

        if (spool != null) { spool.SetRegen(SpoolRegenStoppedAmount, false); }

        _isShowingSpoolRefill = false;
    }
}
