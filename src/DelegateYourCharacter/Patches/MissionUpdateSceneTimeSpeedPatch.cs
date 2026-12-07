using DelegateYourCharacter.Logic;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace DelegateYourCharacter.Patches
{
    [HarmonyPatch(typeof(Mission), "UpdateSceneTimeSpeed")]
    internal static class MissionUpdateSceneTimeSpeedPatch
    {
        private static void Postfix(Mission __instance)
        {
            if (__instance == null || __instance != Mission.Current || __instance.Scene == null)
                return;

            if (!BattleSpeedController.IsActive)
                return;

            if (MissionState.Current != null && MissionState.Current.Paused)
                return;

            if (__instance.IsFastForward)
                return;

            if (__instance.Scene.TimeSpeed < 0.99f)
                return;

            __instance.Scene.TimeSpeed = BattleSpeedController.CurrentMultiplier;
        }
    }
}
