using System;
using HarmonyLib;
using DelegateYourCharacter.Behaviors;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DelegateYourCharacter
{
    public class SubModule : MBSubModuleBase
    {
        private const string HarmonyId = "com.delegateyourcharacter.bannerlord";
        private Harmony _harmony;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            try
            {
                _harmony = new Harmony(HarmonyId);
                _harmony.PatchAll(typeof(SubModule).Assembly);
            }
            catch (Exception ex)
            {
                Debug.Print($"[DelegateYourCharacter] Failed to apply Harmony patches: {ex}", 0, Debug.DebugColor.Red);
            }
        }

        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();

            try
            {
                _harmony?.UnpatchAll(HarmonyId);
            }
            catch (Exception ex)
            {
                Debug.Print($"[DelegateYourCharacter] Error unloading Harmony patches: {ex}", 0, Debug.DebugColor.Yellow);
            }
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (mission != null && mission.CombatType == Mission.MissionCombatType.Combat)
            {
                mission.AddMissionBehavior(new DelegateYourCharacterMissionBehavior());
            }
        }
    }
}
