using System;
using System.Collections.Generic;
using DelegateYourCharacter.Settings;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DelegateYourCharacter.Logic
{
    public static class FormationResolver
    {
        public static Formation ResolveFormation(
            Team playerTeam,
            Agent playerAgent,
            Formation preBattleAssignedFormation,
            DelegateYourCharacterSettings settings,
            out string reason)
        {
            if (playerTeam == null || playerAgent == null)
            {
                reason = "Default";
                return playerAgent?.Formation;
            }

            FormationClass? manualClass = ParseManualFormationClass(settings?.ManualFormationRole?.SelectedValue);
            bool useAsFallback = settings != null && settings.UseManualFormationAsFallback;

            // Only override the character's current/pre-battle formation when the user explicitly
            // picked a manual formation AND did not set it as fallback-only.
            if (manualClass.HasValue && !useAsFallback)
            {
                reason = $"Manual ({FormatClassName(manualClass.Value)})";
                return FindBestMatchingFormation(playerTeam, manualClass.Value);
            }

            // Follow the player's assigned regular formation first (captain or member)
            if (IsRegularPlayerFormation(playerTeam, preBattleAssignedFormation))
            {
                reason = $"Pre-battle ({FormatClassName(preBattleAssignedFormation.RepresentativeClass)})";
                return preBattleAssignedFormation;
            }

            if (IsRegularPlayerFormation(playerTeam, playerAgent.Formation))
            {
                reason = $"Current Formation ({FormatClassName(playerAgent.Formation.RepresentativeClass)})";
                return playerAgent.Formation;
            }

            // Player is not in any regular formation (e.g. GeneralsFormation / no deployment) -> fallback
            if (manualClass.HasValue)
            {
                reason = $"Manual Fallback ({FormatClassName(manualClass.Value)})";
                return FindBestMatchingFormation(playerTeam, manualClass.Value);
            }

            FormationClass fallbackAutoClass = DetermineFormationClassFromEquipment(playerAgent);
            reason = $"Equipment Fallback ({FormatClassName(fallbackAutoClass)})";
            return FindBestMatchingFormation(playerTeam, fallbackAutoClass);
        }

        public static bool IsRegularPlayerFormation(Team playerTeam, Formation formation)
        {
            if (playerTeam == null || formation == null || formation.Team != playerTeam)
                return false;

            if (IsSpecialFormation(formation.FormationIndex))
                return false;

            if (formation == playerTeam.GeneralsFormation || formation == playerTeam.BodyGuardFormation)
                return false;

            return true;
        }

        public static FormationClass? ParseManualFormationClass(string selectedRole)
        {
            if (string.IsNullOrWhiteSpace(selectedRole) ||
                selectedRole.StartsWith("None", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            switch (selectedRole.Trim())
            {
                case "Infantry":
                    return FormationClass.Infantry;
                case "Ranged":
                    return FormationClass.Ranged;
                case "Cavalry":
                    return FormationClass.Cavalry;
                case "Horse Archer":
                    return FormationClass.HorseArcher;
                case "Skirmisher":
                    return FormationClass.Skirmisher;
                case "Heavy Infantry":
                    return FormationClass.HeavyInfantry;
                case "Light Cavalry":
                    return FormationClass.LightCavalry;
                case "Heavy Cavalry":
                    return FormationClass.HeavyCavalry;
                default:
                    return null;
            }
        }

        public static FormationClass DetermineFormationClassFromEquipment(Agent agent)
        {
            bool isMounted = agent != null && agent.HasMount;
            bool isRanged = HasEffectiveRangedSetup(agent);

            if (isMounted)
                return isRanged ? FormationClass.HorseArcher : FormationClass.Cavalry;

            return isRanged ? FormationClass.Ranged : FormationClass.Infantry;
        }

        private static bool HasEffectiveRangedSetup(Agent agent)
        {
            MissionEquipment equipment = agent?.Equipment;
            if (equipment == null)
                return false;

            bool hasBowOrCrossbow = false;
            bool hasSlingOrFirearm = false;
            bool hasThrownWithAmmo = false;
            bool hasMeleeWeapon = false;

            bool hasArrows = false;
            bool hasBolts = false;
            bool hasSlingStones = false;
            bool hasCartridges = false;

            EquipmentIndex[] slots =
            {
                EquipmentIndex.Weapon0,
                EquipmentIndex.Weapon1,
                EquipmentIndex.Weapon2,
                EquipmentIndex.Weapon3
            };

            foreach (EquipmentIndex slot in slots)
            {
                MissionWeapon weapon = equipment[slot];
                if (weapon.IsEmpty)
                    continue;

                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Arrow) && weapon.Amount > 0)
                    hasArrows = true;
                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Bolt) && weapon.Amount > 0)
                    hasBolts = true;
                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.SlingStone) && weapon.Amount > 0)
                    hasSlingStones = true;
                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Cartridge) && weapon.Amount > 0)
                    hasCartridges = true;

                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Bow))
                    hasBowOrCrossbow |= true;
                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Crossbow))
                    hasBowOrCrossbow |= true;
                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Sling) ||
                    weapon.HasAnyUsageWithWeaponClass(WeaponClass.Pistol) ||
                    weapon.HasAnyUsageWithWeaponClass(WeaponClass.Musket))
                    hasSlingOrFirearm = true;

                weapon.GatherInformationFromWeapon(
                    out bool weaponHasMelee,
                    out _,
                    out bool weaponHasPolearm,
                    out _,
                    out bool weaponHasThrown,
                    out _);

                if (weaponHasMelee || weaponHasPolearm)
                    hasMeleeWeapon = true;

                if (weaponHasThrown && weapon.Amount > 0)
                    hasThrownWithAmmo = true;
            }

            // Verify projectile weapons actually have matching ammo
            foreach (EquipmentIndex slot in slots)
            {
                MissionWeapon weapon = equipment[slot];
                if (weapon.IsEmpty)
                    continue;

                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Bow) && hasArrows)
                    return true;
                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Crossbow) && hasBolts)
                    return true;
                if (weapon.HasAnyUsageWithWeaponClass(WeaponClass.Sling) && hasSlingStones)
                    return true;
                if ((weapon.HasAnyUsageWithWeaponClass(WeaponClass.Pistol) ||
                     weapon.HasAnyUsageWithWeaponClass(WeaponClass.Musket)) && hasCartridges)
                    return true;
            }

            if ((hasBowOrCrossbow || hasSlingOrFirearm) && (hasArrows || hasBolts || hasSlingStones || hasCartridges))
                return true;

            // Only classify throwing-only loadouts as ranged when no melee weapon is equipped
            return hasThrownWithAmmo && !hasMeleeWeapon;
        }

        public static Formation FindBestMatchingFormation(Team team, FormationClass desiredClass)
        {
            if (team == null)
                return null;

            Formation exactActive = FindActiveFormationByClass(team, desiredClass);
            if (exactActive != null)
                return exactActive;

            foreach (FormationClass fallbackClass in GetFallbackChain(desiredClass))
            {
                Formation fallbackActive = FindActiveFormationByClass(team, fallbackClass);
                if (fallbackActive != null)
                    return fallbackActive;
            }

            foreach (Formation formation in team.FormationsIncludingEmpty)
            {
                if (formation != null && formation.CountOfUnits > 0 && !IsSpecialFormation(formation.FormationIndex))
                    return formation;
            }

            Formation emptyMatch = team.GetFormation(desiredClass);
            if (emptyMatch != null)
                return emptyMatch;

            return team.GetFormation(FormationClass.Infantry);
        }

        private static Formation FindActiveFormationByClass(Team team, FormationClass targetClass)
        {
            foreach (Formation formation in team.FormationsIncludingEmpty)
            {
                if (formation == null || formation.CountOfUnits <= 0)
                    continue;

                if (IsSpecialFormation(formation.FormationIndex) && !IsSpecialFormation(targetClass))
                    continue;

                if (formation.RepresentativeClass == targetClass ||
                    formation.LogicalClass == targetClass ||
                    formation.PhysicalClass == targetClass ||
                    formation.FormationIndex == targetClass)
                {
                    return formation;
                }
            }

            return null;
        }

        private static bool IsSpecialFormation(FormationClass formationClass)
        {
            return formationClass == FormationClass.General || formationClass == FormationClass.Bodyguard;
        }

        private static IEnumerable<FormationClass> GetFallbackChain(FormationClass desiredClass)
        {
            switch (desiredClass)
            {
                case FormationClass.HorseArcher:
                    return new[] { FormationClass.Cavalry, FormationClass.LightCavalry, FormationClass.Ranged, FormationClass.Infantry };
                case FormationClass.Cavalry:
                case FormationClass.LightCavalry:
                case FormationClass.HeavyCavalry:
                    return new[] { FormationClass.Cavalry, FormationClass.HeavyCavalry, FormationClass.LightCavalry, FormationClass.HorseArcher, FormationClass.Infantry };
                case FormationClass.Ranged:
                    return new[] { FormationClass.Skirmisher, FormationClass.HorseArcher, FormationClass.Infantry };
                case FormationClass.Skirmisher:
                    return new[] { FormationClass.Ranged, FormationClass.Infantry, FormationClass.LightCavalry };
                case FormationClass.HeavyInfantry:
                    return new[] { FormationClass.Infantry, FormationClass.Skirmisher, FormationClass.Cavalry };
                default:
                    return new[] { FormationClass.Infantry, FormationClass.HeavyInfantry, FormationClass.Skirmisher, FormationClass.Ranged, FormationClass.Cavalry };
            }
        }

        public static string FormatClassName(FormationClass formationClass)
        {
            switch (formationClass)
            {
                case FormationClass.HorseArcher:
                    return "Horse Archer";
                case FormationClass.HeavyInfantry:
                    return "Heavy Infantry";
                case FormationClass.LightCavalry:
                    return "Light Cavalry";
                case FormationClass.HeavyCavalry:
                    return "Heavy Cavalry";
                default:
                    return formationClass.ToString();
            }
        }
    }
}
