using System;
using Bannerlord.UIExtenderEx;
using DelegateYourCharacter.Behaviors;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DelegateYourCharacter
{
    public class SubModule : MBSubModuleBase
    {
        private const string HarmonyId = "com.delegateyourcharacter.bannerlord";
        internal static Harmony HarmonyInstance { get; private set; }
        private UIExtender _uiExtender;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            try
            {
                _uiExtender = UIExtender.Create("DelegateYourCharacter");
                _uiExtender.Register(typeof(SubModule).Assembly);
                _uiExtender.Enable();
            }
            catch (Exception ex)
            {
                Debug.Print($"[DelegateYourCharacter] Failed to initialize UIExtender: {ex}", 0, Debug.DebugColor.Red);
            }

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

            try
            {
                _uiExtender?.Disable();
                _uiExtender?.Deregister();
                _uiExtender = null;
            }
            catch (Exception ex)
            {
                Debug.Print($"[DelegateYourCharacter] Error unloading UIExtender: {ex}", 0, Debug.DebugColor.Yellow);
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
