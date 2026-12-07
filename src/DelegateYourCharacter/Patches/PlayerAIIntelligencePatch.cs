using System;
using System.Collections.Generic;
using System.Reflection;
using DelegateYourCharacter.Behaviors;
using DelegateYourCharacter.Settings;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DelegateYourCharacter.Patches
{
    [HarmonyPatch(typeof(AgentStatCalculateModel))]
    internal static class PlayerAIIntelligencePatch
    {
        [ThreadStatic]
        private static bool _forcingMaxAIForPlayer;

        private static readonly HashSet<Type> PatchedDifficultyTypes = new HashSet<Type>();
        private static readonly object PatchLock = new object();

        public static void EnsureDifficultyModifierPatched(Harmony harmony, AgentStatCalculateModel model)
        {
            if (harmony == null || model == null)
                return;

            Type modelType = model.GetType();
            lock (PatchLock)
            {
                if (!PatchedDifficultyTypes.Add(modelType))
                    return;

                MethodInfo target = AccessTools.Method(modelType, "GetDifficultyModifier");
                if (target != null && !target.IsAbstract)
                {
                    harmony.Patch(
                        target,
                        postfix: new HarmonyMethod(typeof(PlayerAIIntelligencePatch), nameof(GetDifficultyModifierPostfix)));
                }
            }
        }

        [HarmonyPatch("SetAiRelatedProperties")]
        [HarmonyPrefix]
        private static void SetAiRelatedPropertiesPrefix(Agent agent)
        {
            _forcingMaxAIForPlayer = ShouldMaximizeForAgent(agent);
        }

        [HarmonyPatch("SetAiRelatedProperties")]
        [HarmonyFinalizer]
        private static void SetAiRelatedPropertiesFinalizer()
        {
            _forcingMaxAIForPlayer = false;
        }

        [HarmonyPatch("CalculateAILevel")]
        [HarmonyPostfix]
        private static void CalculateAILevelPostfix(Agent agent, ref float __result)
        {
            if (_forcingMaxAIForPlayer || ShouldMaximizeForAgent(agent))
            {
                __result = 1.0f;
            }
        }

        [HarmonyPatch(nameof(AgentStatCalculateModel.CalculateAIAttackOnDecideMaxValue))]
        [HarmonyPostfix]
        private static void CalculateAIAttackOnDecideMaxValuePostfix(ref float __result)
        {
            if (_forcingMaxAIForPlayer)
            {
                __result = 0.48f;
            }
        }

        private static void GetDifficultyModifierPostfix(ref float __result)
        {
            if (_forcingMaxAIForPlayer)
            {
                __result = 1.0f;
            }
        }

        private static bool ShouldMaximizeForAgent(Agent agent)
        {
            if (agent == null || !DelegateYourCharacterMissionBehavior.IsDelegatedPlayerAgent(agent))
                return false;

            DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
            return settings != null && settings.EnableMod && settings.MaximizePlayerAIIntelligence;
        }
    }
}
