using System.Diagnostics.CodeAnalysis;

using Az21.Silksong.NeedolinSilkRefill.Effect;
using Az21.Silksong.NeedolinSilkRefill.Patch;
using Az21.Silksong.NeedolinSilkRefill.Refill;
using Az21.Silksong.Shared;
using Az21.Silksong.Shared.Logging;

using BepInEx;

using HarmonyLib;

using UnityEngine;

namespace Az21.Silksong.NeedolinSilkRefill;

/// <summary>Entry point for the Needolin Silk Refill mod; suppresses Needolin silk drain and refills silk at the compiled speed variant.</summary>
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInProcess(GameConstants.ProcessName)]
[SuppressMessage(
    "Design",
    "CA1001:Types that own disposable fields should be disposable",
    Justification = "Unity controls BaseUnityPlugin lifetime and invokes OnDestroy for deterministic cleanup."
)]
public sealed class Plugin : BaseUnityPlugin
{
    internal const string ObjectNamePrefix = "Az21.Silksong.NeedolinSilkRefill";

    private const float RefillSoundVolume = 0.6f;
    private const float SylphsongSoundVolume = 1.0f;
    private const float GlowOffsetY = 0.0f;
    private const int SpoolRegenActiveAmount = 1;
    private const int SpoolRegenStoppedAmount = 0;

    private SilkRefillAccumulator? _accumulator;
    private Harmony? _harmony;
    private bool _isShowingSpoolRefill;
    private RefillAudioPlayer? _refillAudioPlayer;
    private SylphsongRefillEffect? _sylphsongEffect;

    private void Awake()
    {
        Harmony harmony = new(MyPluginInfo.PLUGIN_GUID);
        harmony.PatchAll(typeof(TakeSilkV2Patch));
        _harmony = harmony;

        _accumulator = new(RefillVariantInfo.SpeedMultiplier);
        _refillAudioPlayer = new(Logger, RefillSoundVolume);
        _sylphsongEffect = new(Logger, GlowOffsetY, SylphsongSoundVolume);

        Logger.LogLoaded(MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION);
    }

    private void Update()
    {
        SilkRefillAccumulator? accumulator = _accumulator;
        if (accumulator is null) { return; }

        bool isPerforming = HeroPerformanceRegion.IsPerforming;
        HeroController? hero = isPerforming ? HeroController.instance : null;
        PlayerData? playerData = hero != null ? hero.playerData : null;
        if (!isPerforming || hero == null || playerData is null)
        {
            StopRefillEffects(accumulator, GlowHideReason.Stopped);
            return;
        }

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f) { return; }

        int currentSilkMax = playerData.CurrentSilkMax;
        int granted = accumulator.Advance(deltaTime, playerData.silk, currentSilkMax);
        if (granted > 0)
        {
            // AddSilk also clears SilkSpool regen state, so update _isShowingSpoolRefill right after.
            hero.AddSilk(granted, false);
            _isShowingSpoolRefill = false;
            _refillAudioPlayer?.Play();
        }

        bool shouldShowSpoolRefill = SilkRefillCalculator.ShouldShowSpoolRefill(
            isPerforming,
            playerData.silk,
            currentSilkMax
        );
        SetSpoolRefill(shouldShowSpoolRefill);
        if (shouldShowSpoolRefill)
        {
            _sylphsongEffect?.ShowGlow(hero.transform);
            _sylphsongEffect?.PlayAudioIfIdle();
            return;
        }

        GlowHideReason hideReason = SilkRefillCalculator.ComputeGlowHideReason(
            isPerforming,
            playerData.silk,
            currentSilkMax
        );
        _sylphsongEffect?.Hide(hideReason);
    }

    private void OnDestroy()
    {
        SetSpoolRefill(false);
        _sylphsongEffect?.Dispose();
        _sylphsongEffect = null;
        _harmony?.UnpatchSelf();
        _harmony = null;
        _refillAudioPlayer?.Dispose();
        _refillAudioPlayer = null;
        _accumulator?.Reset();
    }

    private void StopRefillEffects(SilkRefillAccumulator accumulator, GlowHideReason reason)
    {
        accumulator.Reset();
        SetSpoolRefill(false);
        _sylphsongEffect?.Hide(reason);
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
