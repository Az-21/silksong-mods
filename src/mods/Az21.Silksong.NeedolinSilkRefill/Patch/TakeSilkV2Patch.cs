using HarmonyLib;

using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using UnityEngine;

namespace Az21.Silksong.NeedolinSilkRefill.Patch;

/// <summary>Suppresses vanilla Needolin silk drain without mutating PlayMaker action state.</summary>
[HarmonyPatch(typeof(TakeSilkV2), nameof(TakeSilkV2.OnEnter))]
internal static class TakeSilkV2Patch
{
    // Relies on PlayMaker action TakeSilkV2.OnEnter calling Finish() when its work is complete.
    [HarmonyPrefix]
    private static bool Prefix(TakeSilkV2 __instance)
    {
        if (__instance is null) { return true; }

        bool isActiveUse = __instance.TakeSource?.Value is SilkSpool.SilkTakeSource.ActiveUse;
        FsmState? state = __instance.State;
        Fsm? fsm = __instance.Fsm;
        if (!isActiveUse || state is null || fsm is null || !NeedolinStateMatcher.IsDrainState(state.Name))
        {
            return true;
        }

        bool isHeroOwner = IsOwnedByHero(fsm);
        bool hasPlayNeedolinState = ContainsPlayNeedolinState(fsm);
        if (!NeedolinStateMatcher.IsDrainTarget(isActiveUse, isHeroOwner, state.Name, hasPlayNeedolinState))
        {
            return true;
        }

        __instance.Finish();
        return false;
    }

    private static bool IsOwnedByHero(Fsm fsm)
    {
        HeroController? hero = HeroController.SilentInstance;
        GameObject? ownerObject = fsm.GameObject;
        return hero != null && ownerObject != null && ownerObject.transform.IsChildOf(hero.transform);
    }

    private static bool ContainsPlayNeedolinState(Fsm fsm)
    {
        FsmState[]? states = fsm.States;
        if (states is null) { return false; }

        for (int i = 0; i < states.Length; i++)
        {
            FsmState? candidate = states[i];
            if (candidate is not null && NeedolinStateMatcher.IsPlayNeedolinState(candidate.Name)) { return true; }
        }

        return false;
    }
}
