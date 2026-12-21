using UnityEngine;
using UnityEngine.Audio;

namespace Az21.Silksong.Shared.Unity;

/// <summary>Resolves Silksong audio mixer groups from loaded game prefabs so mod audio follows player volume settings.</summary>
public static class GameAudioMixer
{
    /// <summary>Attempts to resolve the game's SFX <see cref="AudioMixerGroup" /> from the hero audio prefab or global 2D audio prefab. Must be called on the Unity main thread.</summary>
    /// <returns>The resolved mixer group, or <see langword="null" /> if the game prefabs are not initialized yet.</returns>
    public static AudioMixerGroup? TryResolveSfxGroup()
    {
        HeroController? hero = HeroController.SilentInstance;
        AudioSource? heroSourcePrefab
            = hero != null && hero.AudioCtrl != null ? hero.AudioCtrl.audioSourcePrefab : null;
        if (heroSourcePrefab != null && heroSourcePrefab.outputAudioMixerGroup != null)
        {
            return heroSourcePrefab.outputAudioMixerGroup;
        }

        AudioSource? default2DPrefab = GlobalSettings.Audio.Default2DAudioSourcePrefab;
        if (default2DPrefab != null && default2DPrefab.outputAudioMixerGroup != null)
        {
            return default2DPrefab.outputAudioMixerGroup;
        }

        return null;
    }
}
