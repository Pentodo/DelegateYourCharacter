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
        internal static Harmony HarmonyInstance { get; private set; }

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            try
            {
                HarmonyInstance = new Harmony(HarmonyId);
                HarmonyInstance.PatchAll(typeof(SubModule).Assembly);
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
                HarmonyInstance?.UnpatchAll(HarmonyId);
                HarmonyInstance = null;
            }
            catch (Exception ex)
            {
                Debug.Print($"[DelegateYourCharacter] Error unloading Harmony patches: {ex}", 0, Debug.DebugColor.Yellow);
            }
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (mission != null &&
                (mission.CombatType == Mission.MissionCombatType.Combat ||
                 mission.CombatType == Mission.MissionCombatType.ArenaCombat))
            {
                mission.AddMissionBehavior(new DelegateYourCharacterMissionBehavior());
            }
        }
    }
}
