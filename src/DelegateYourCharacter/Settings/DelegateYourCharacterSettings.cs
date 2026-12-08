using DelegateYourCharacter.Logic;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;

namespace DelegateYourCharacter.Settings
{
    public sealed class DelegateYourCharacterSettings : AttributeGlobalSettings<DelegateYourCharacterSettings>
    {
        private static readonly string[] FormationRoleOptions =
        {
            "None (Auto from Equipment)",
            "Infantry",
            "Ranged",
            "Cavalry",
            "Horse Archer",
            "Skirmisher",
            "Heavy Infantry",
            "Light Cavalry",
            "Heavy Cavalry"
        };

        public override string Id => "DelegateYourCharacter_v2";
        public override string DisplayName => "Delegate Your Character";
        public override string FolderName => "DelegateYourCharacter";
        public override string FormatType => "json2";

        [SettingPropertyBool(
            "Enable Mod",
            Order = 0,
            RequireRestart = false,
            HintText = "Master toggle for Delegate Your Character.")]
        [SettingPropertyGroup("General", GroupOrder = 0)]
        public bool EnableMod { get; set; } = true;

        [SettingPropertyDropdown(
            "Toggle AI Control Key",
            Order = 1,
            RequireRestart = false,
            HintText = "Hotkey used in battle to hand over or retake control of your character.")]
        [SettingPropertyGroup("General", GroupOrder = 0)]
        public Dropdown<string> ToggleAIControlKey { get; set; } =
            new Dropdown<string>(KeyBindingHelper.GetKeyList(), KeyBindingHelper.GetDefaultIndex("F10"));

        [SettingPropertyDropdown(
            "Player Formation Menu Key",
            Order = 2,
            RequireRestart = false,
            HintText = "Hotkey used in battle to open the manual player formation selection menu (F11 by default).")]
        [SettingPropertyGroup("General", GroupOrder = 0)]
        public Dropdown<string> FormationMenuKey { get; set; } =
            new Dropdown<string>(KeyBindingHelper.GetKeyList(), KeyBindingHelper.GetDefaultIndex("F11"));

        [SettingPropertyBool(
            "Show Buttons In Order Menu",
            Order = 3,
            RequireRestart = false,
            HintText = "Show Delegate Character (F10), Player Role (F11), and Battle Speed (F12) buttons inside the native battle order menu.")]
        [SettingPropertyGroup("General", GroupOrder = 0)]
        public bool ShowInOrderMenu { get; set; } = true;

        [SettingPropertyBool(
            "Disable Delegate Command On Return",
            Order = 4,
            RequireRestart = false,
            HintText = "If enabled, turns off Delegate Command on formations delegated by this mod when retaking manual control. Disabled by default so formations keep fighting instead of standing still.")]
        [SettingPropertyGroup("General", GroupOrder = 0)]
        public bool DisableDelegateCommandOnReturn { get; set; } = false;

        [SettingPropertyBool(
            "Maximize Player AI Intelligence",
            Order = 5,
            RequireRestart = false,
            HintText = "Sets your character's native combat AI level and difficulty modifier to the maximum possible (1.0 / Challenging) while AI control is active. Only affects your character.")]
        [SettingPropertyGroup("General", GroupOrder = 0)]
        public bool MaximizePlayerAIIntelligence { get; set; } = true;

        [SettingPropertyBool(
            "Show Status Messages",
            Order = 6,
            RequireRestart = false,
            HintText = "Display brief status notifications in the battle log when toggling AI control or battle speed.")]
        [SettingPropertyGroup("General", GroupOrder = 0)]
        public bool ShowStatusMessages { get; set; } = true;

        [SettingPropertyDropdown(
            "Manual Player Formation",
            Order = 0,
            RequireRestart = false,
            HintText = "Primary formation role for your character (or fallback when 'Use Manual Formation Only as Fallback' is enabled). 'None' automatically inspects your equipped gear.")]
        [SettingPropertyGroup("Formation Assignment", GroupOrder = 1)]
        public Dropdown<string> ManualFormationRole { get; set; } =
            new Dropdown<string>(FormationRoleOptions, 0);

        [SettingPropertyBool(
            "Use Manual Formation Only as Fallback",
            Order = 1,
            RequireRestart = false,
            HintText = "If checked, follows your pre-battle Order of Battle assignment (captain or member) first. Only uses Manual Player Formation (or equipment auto-detection if None) in battles without pre-battle deployment.")]
        [SettingPropertyGroup("Formation Assignment", GroupOrder = 1)]
        public bool UseManualFormationAsFallback { get; set; } = false;

        [SettingPropertyDropdown(
            "Battle Speed Menu Key",
            Order = 0,
            RequireRestart = false,
            HintText = "Hotkey used in battle to open the Battle Speed selection submenu (1x, 3x, 5x, 10x), or cycle speed presets in tournaments/solo duels without an order menu (F12 by default).")]
        [SettingPropertyGroup("Battle Speed", GroupOrder = 2)]
        public Dropdown<string> ToggleBattleSpeedKey { get; set; } =
            new Dropdown<string>(KeyBindingHelper.GetKeyList(), KeyBindingHelper.GetDefaultIndex("F12"));

        [SettingPropertyFloatingInteger(
            "Default Battle Speed Multiplier",
            1.5f,
            10.0f,
            "#0.0x",
            Order = 1,
            RequireRestart = false,
            HintText = "Default time speed multiplier used while Delegate Character is active (can also be switched live in battle via F12: 1x, 3x, 5x, 10x).")]
        [SettingPropertyGroup("Battle Speed", GroupOrder = 2)]
        public float BattleSpeedMultiplier { get; set; } = 3.0f;

        [SettingPropertyBool(
            "Enable Battle Speed On Delegate",
            Order = 2,
            RequireRestart = false,
            HintText = "If enabled, Battle Speed starts at your Default Battle Speed Multiplier when activating Delegate Character. If disabled, starts at 1x until you select 3x, 5x, or 10x via F12. Battle Speed only runs while Delegate Character is active.")]
        [SettingPropertyGroup("Battle Speed", GroupOrder = 2)]
        public bool EnableSpeedOnDelegate { get; set; } = true;

        [SettingPropertyBool(
            "Require Active Enemies",
            Order = 0,
            RequireRestart = false,
            HintText = "Blocks AI delegation and battle speed when no active enemies are in the scene, and automatically disables both once the last enemy is defeated.")]
        [SettingPropertyGroup("Combat & Tournaments", GroupOrder = 3)]
        public bool RequireActiveEnemies { get; set; } = true;

        [SettingPropertyBool(
            "Auto-Resume Next Tournament Round",
            Order = 1,
            RequireRestart = false,
            HintText = "Enabled by default. If you manually activated Delegate Character in the current tournament, automatically re-enables it (with its active speed) at the start of the next round until the tournament ends or you turn it off manually. Never carries over to another tournament.")]
        [SettingPropertyGroup("Combat & Tournaments", GroupOrder = 3)]
        public bool PersistAcrossTournamentRounds { get; set; } = true;

        [SettingPropertyBool(
            "Auto-Resume in Hideout Boss Fight",
            Order = 2,
            RequireRestart = false,
            HintText = "Enabled by default. If you manually activated Delegate Character during the hideout clear, automatically re-enables it (with its active speed) when the bandit leader fight starts (duel or all-out fight). Never carries over to another hideout.")]
        [SettingPropertyGroup("Combat & Tournaments", GroupOrder = 3)]
        public bool PersistIntoHideoutBossFight { get; set; } = true;

        [SettingPropertyBool(
            "Auto-Resume in Multi-Phase & Wave Fights",
            Order = 3,
            RequireRestart = false,
            HintText = "Enabled by default. If you manually activated Delegate Character in the current mission, automatically re-enables it when a new wave or combat phase starts after previous enemies were cleared (e.g. Prison Breaks phase 2, Arena Practice Fight wave gaps, storyline multi-stage battles, or delayed reinforcements). Never carries over to another mission.")]
        [SettingPropertyGroup("Combat & Tournaments", GroupOrder = 3)]
        public bool PersistAcrossMultiPhaseFights { get; set; } = true;
    }
}
