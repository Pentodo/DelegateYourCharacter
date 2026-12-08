using System;
using System.Collections.Generic;
using DelegateYourCharacter.Logic;
using DelegateYourCharacter.Patches;
using DelegateYourCharacter.Settings;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace DelegateYourCharacter.Behaviors
{
    public class DelegateYourCharacterMissionBehavior : MissionBehavior
    {
        private const float TournamentResumeDelaySeconds = 0.35f;

        private static readonly Color InfoColor = new Color(0.35f, 0.88f, 0.55f, 1.0f);
        private static readonly Color RestoreColor = new Color(0.92f, 0.78f, 0.35f, 1.0f);
        private static readonly Color SpeedColor = new Color(0.45f, 0.80f, 1.0f, 1.0f);

        private static Agent _activeDelegatedAgent;

        public static DelegateYourCharacterMissionBehavior Current { get; private set; }

        public static bool IsDelegatedPlayerAgent(Agent agent)
        {
            return agent != null && ReferenceEquals(agent, _activeDelegatedAgent);
        }

        public bool IsPlayerDelegated => _isPlayerDelegated;

        private Agent _playerAgent;
        private bool _isPlayerDelegated;
        private bool _lastMaximizeAIIntelligence;
        private bool _hadPreBattleDeployment;
        private Formation _preBattleAssignedFormation;
        private Formation _originalFormationBeforeDelegate;
        private bool _wasCaptainBeforeDelegate;
        private Formation _battleFormationOverride;
        private FormationClass? _battleFormationClassOverride;
        private float? _battleSpeedOverride;
        private float _lastObservedMcmSpeed = -1f;
        private readonly HashSet<Formation> _formationsDelegatedByMod = new HashSet<Formation>();

        private bool _tournamentChecked;
        private bool _isTournamentMission;
        private bool _isHideoutMission;
        private bool _tournamentKeepDelegated;
        private float _tournamentAutoResumeDelay;
        private Agent _lastAutoResumedAgent;

        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

        public override void OnBehaviorInitialize()
        {
            base.OnBehaviorInitialize();
            Current = this;
        }

        public override void AfterStart()
        {
            base.AfterStart();
            Current = this;
            DetectTournamentMission();

            if (Mission != null && Mission.Mode == MissionMode.Deployment)
                _hadPreBattleDeployment = true;
        }

        public override void OnMissionModeChange(MissionMode oldMissionMode, bool atStart)
        {
            base.OnMissionModeChange(oldMissionMode, atStart);

            if (Mission == null)
                return;

            if (Mission.Mode == MissionMode.Deployment)
            {
                _hadPreBattleDeployment = true;
            }
            else if (oldMissionMode == MissionMode.Deployment && Mission.Mode == MissionMode.Battle)
            {
                _hadPreBattleDeployment = true;
                CapturePreBattleFormation();
            }
        }

        public override void OnDeploymentFinished()
        {
            base.OnDeploymentFinished();
            _hadPreBattleDeployment = true;
            CapturePreBattleFormation();
        }

        public override void OnAfterDeploymentFinished()
        {
            base.OnAfterDeploymentFinished();
            _hadPreBattleDeployment = true;
            CapturePreBattleFormation();
        }

        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);

            if (Mission == null || Mission.IsMissionEnding || Mission.MissionEnded)
                return;

            if (!_tournamentChecked)
                DetectTournamentMission();

            DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
            if (settings == null || !settings.EnableMod)
            {
                _tournamentKeepDelegated = false;
                if (_isPlayerDelegated)
                    DisablePlayerDelegation(settings, isManual: false);
                if (BattleSpeedController.IsActive)
                    BattleSpeedController.Disable(Mission);
                return;
            }

            if (_lastObservedMcmSpeed < 0f)
            {
                _lastObservedMcmSpeed = settings.BattleSpeedMultiplier;
            }
            else if (Math.Abs(settings.BattleSpeedMultiplier - _lastObservedMcmSpeed) > 0.01f)
            {
                _lastObservedMcmSpeed = settings.BattleSpeedMultiplier;
                _battleSpeedOverride = null;
                OrderMenuPatch.RefreshCustomOrderStates();
            }

            if (!IsPersistAcrossPhasesActive(settings))
            {
                _tournamentKeepDelegated = false;
            }

            Agent currentMain = Mission.MainAgent;
            bool inCombatMode = IsCombatModeActive();
            Agent enemyRef = (_isPlayerDelegated && _playerAgent != null && _playerAgent.IsActive())
                ? _playerAgent
                : currentMain;
            bool hasEnemies = inCombatMode && HasActiveEnemiesInScene(enemyRef);
            bool combatAllowed = inCombatMode && (!settings.RequireActiveEnemies || hasEnemies);

            if (!combatAllowed)
            {
                bool preserveForNextPhase = IsPersistAcrossPhasesActive(settings);

                // Allow auto-resume on the next phase even if the same agent keeps fighting (e.g. hideout boss duel)
                if (preserveForNextPhase)
                    _lastAutoResumedAgent = null;

                if (_isPlayerDelegated)
                {
                    if (!preserveForNextPhase)
                        _tournamentKeepDelegated = false;

                    DisablePlayerDelegation(
                        settings,
                        isManual: false,
                        reasonMessage: inCombatMode ? "No active enemies remaining" : null);
                }
                else if (BattleSpeedController.IsActive)
                {
                    BattleSpeedController.Disable(Mission);
                    OrderMenuPatch.RefreshCustomOrderStates();
                }

                _tournamentAutoResumeDelay = TournamentResumeDelaySeconds;
            }
            else if (_isPlayerDelegated && (_playerAgent == null || !_playerAgent.IsActive()))
            {
                bool wasDefeated = _playerAgent != null &&
                    (_playerAgent.State == AgentState.Unconscious || _playerAgent.State == AgentState.Killed);

                _isPlayerDelegated = false;
                _activeDelegatedAgent = null;
                _formationsDelegatedByMod.Clear();

                if (BattleSpeedController.IsActive)
                    BattleSpeedController.Disable(Mission);

                if (!IsPersistAcrossPhasesActive(settings) || (wasDefeated && !_isTournamentMission))
                {
                    _tournamentKeepDelegated = false;
                }

                _tournamentAutoResumeDelay = TournamentResumeDelaySeconds;
                OrderMenuPatch.RefreshCustomOrderStates();
            }
            else if (_isPlayerDelegated && _playerAgent != null && _playerAgent.IsActive())
            {
                if (_playerAgent.IsPaused)
                    _playerAgent.SetIsAIPaused(false);

                if (_playerAgent.MountAgent != null && _playerAgent.MountAgent.IsActive() && _playerAgent.MountAgent.IsPaused)
                    _playerAgent.MountAgent.SetIsAIPaused(false);

                if (_lastMaximizeAIIntelligence != settings.MaximizePlayerAIIntelligence)
                {
                    _lastMaximizeAIIntelligence = settings.MaximizePlayerAIIntelligence;
                    _playerAgent.UpdateAgentStats();
                }
            }

            if (!_isPlayerDelegated)
            {
                if (BattleSpeedController.IsActive)
                {
                    BattleSpeedController.Disable(Mission);
                    OrderMenuPatch.RefreshCustomOrderStates();
                }
            }
            else if (combatAllowed && _playerAgent != null && _playerAgent.IsActive())
            {
                float configuredSpeed = GetConfiguredSpeedMultiplier(settings);
                if (configuredSpeed > 1.05f)
                {
                    if (BattleSpeedController.IsActive)
                        BattleSpeedController.UpdateMultiplier(Mission, configuredSpeed);
                    else
                        BattleSpeedController.Enable(Mission, configuredSpeed);
                }
                else if (BattleSpeedController.IsActive)
                {
                    BattleSpeedController.Disable(Mission);
                }
            }

            if (IsPersistAcrossPhasesActive(settings) &&
                combatAllowed &&
                _tournamentKeepDelegated &&
                currentMain != null &&
                currentMain.IsActive() &&
                !ReferenceEquals(currentMain, _lastAutoResumedAgent))
            {
                _tournamentAutoResumeDelay -= dt;
                if (_tournamentAutoResumeDelay <= 0f)
                {
                    _lastAutoResumedAgent = currentMain;

                    if (!_isPlayerDelegated)
                    {
                        EnablePlayerDelegation(settings, isAutoResume: true);
                    }
                }
            }

            if (MissionState.Current != null && MissionState.Current.Paused)
                return;

            if (!IsGameplayInputActive())
                return;

            if (KeyBindingHelper.TryParseKey(settings.ToggleAIControlKey?.SelectedValue, out InputKey aiKey) &&
                Input.IsKeyPressed(aiKey))
            {
                HandleToggleDelegationInput(settings, currentMain, combatAllowed);
                OrderMenuPatch.RefreshCustomOrderStates();
            }

            if (KeyBindingHelper.TryParseKey(settings.ToggleBattleSpeedKey?.SelectedValue, out InputKey speedKey) &&
                Input.IsKeyPressed(speedKey))
            {
                if (!OrderMenuPatch.ToggleSpeedSubmenu())
                {
                    CycleBattleSpeedPreset(settings);
                }
            }

            if (KeyBindingHelper.TryParseKey(settings.FormationMenuKey?.SelectedValue, out InputKey formMenuKey) &&
                Input.IsKeyPressed(formMenuKey))
            {
                Team playerTeam = currentMain?.Team ?? Mission.PlayerTeam;
                if (IsNoFormationCombat(playerTeam))
                {
                    if (settings.ShowStatusMessages)
                    {
                        DisplayMessage("[Delegate Your Character] No formations available in this battle", RestoreColor);
                    }
                }
                else
                {
                    OrderMenuPatch.ToggleFormationSubmenu();
                }
            }
        }

        public bool CanUseCombatControls()
        {
            if (Mission == null || Mission.IsMissionEnding || Mission.MissionEnded)
                return false;

            DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
            if (settings == null || !settings.EnableMod || !IsCombatModeActive())
                return false;

            Agent enemyRef = (_isPlayerDelegated && _playerAgent != null && _playerAgent.IsActive())
                ? _playerAgent
                : Mission.MainAgent;

            return !settings.RequireActiveEnemies || HasActiveEnemiesInScene(enemyRef);
        }

        public void ToggleDelegationFromUI()
        {
            DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
            if (settings == null || !settings.EnableMod)
                return;

            Agent currentMain = Mission?.MainAgent;
            bool combatAllowed = CanUseCombatControls();
            HandleToggleDelegationInput(settings, currentMain, combatAllowed);
            OrderMenuPatch.RefreshCustomOrderStates();
        }

        public static string FormatSpeedMultiplier(float multiplier)
        {
            double rounded = Math.Round(multiplier);
            if (Math.Abs(multiplier - rounded) < 0.05)
                return $"{(int)rounded}x";

            return $"{multiplier:0.0}x";
        }

        public static List<float> GetSpeedPresets(float mcmMultiplier)
        {
            List<float> presets = new List<float> { 1.0f, 3.0f, 5.0f, 10.0f };
            if (!float.IsNaN(mcmMultiplier) && !float.IsInfinity(mcmMultiplier) && mcmMultiplier > 1.05f)
            {
                float clamped = Math.Max(1.0f, Math.Min(10.0f, mcmMultiplier));
                bool alreadyPresent = false;
                foreach (float preset in presets)
                {
                    if (Math.Abs(preset - clamped) < 0.05f)
                    {
                        alreadyPresent = true;
                        break;
                    }
                }

                if (!alreadyPresent)
                {
                    presets.Add(clamped);
                    presets.Sort();
                }
            }

            return presets;
        }

        public float GetConfiguredSpeedMultiplier(DelegateYourCharacterSettings settings = null)
        {
            settings = settings ?? DelegateYourCharacterSettings.Instance;

            if (_battleSpeedOverride.HasValue)
                return _battleSpeedOverride.Value;

            if (settings == null || !settings.EnableSpeedOnDelegate)
                return 1.0f;

            float mcmSpeed = settings.BattleSpeedMultiplier;
            if (float.IsNaN(mcmSpeed) || float.IsInfinity(mcmSpeed))
                return 3.0f;

            return Math.Max(1.0f, Math.Min(10.0f, mcmSpeed));
        }

        public bool IsSelectedSpeedChoice(float multiplier)
        {
            return Math.Abs(GetConfiguredSpeedMultiplier() - multiplier) < 0.05f;
        }

        public string GetSpeedMenuButtonLabel()
        {
            return $"Speed: {FormatSpeedMultiplier(GetConfiguredSpeedMultiplier())}";
        }

        public void SelectBattleSpeedFromUI(float multiplier)
        {
            float sanitized = (float.IsNaN(multiplier) || float.IsInfinity(multiplier))
                ? 1.0f
                : Math.Max(1.0f, Math.Min(10.0f, multiplier));
            if (sanitized <= 1.05f)
                sanitized = 1.0f;

            _battleSpeedOverride = sanitized;
            DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;

            if (_isPlayerDelegated && CanUseCombatControls())
            {
                if (sanitized > 1.05f)
                {
                    BattleSpeedController.Enable(Mission, sanitized);
                    if (settings?.ShowStatusMessages == true)
                    {
                        DisplayMessage(
                            $"[Delegate Your Character] Battle Speed -> {FormatSpeedMultiplier(BattleSpeedController.CurrentMultiplier)}",
                            SpeedColor);
                    }
                }
                else
                {
                    BattleSpeedController.Disable(Mission);
                    if (settings?.ShowStatusMessages == true)
                    {
                        DisplayMessage("[Delegate Your Character] Battle Speed -> 1x (Normal)", SpeedColor);
                    }
                }
            }
            else
            {
                if (BattleSpeedController.IsActive)
                    BattleSpeedController.Disable(Mission);

                if (settings?.ShowStatusMessages == true)
                {
                    if (sanitized > 1.05f)
                    {
                        string aiKey = settings.ToggleAIControlKey?.SelectedValue ?? "F10";
                        DisplayMessage(
                            $"[Delegate Your Character] Target speed -> {FormatSpeedMultiplier(sanitized)} (active when {aiKey} Delegate is On)",
                            SpeedColor);
                    }
                    else
                    {
                        DisplayMessage("[Delegate Your Character] Target speed -> 1x (Normal)", SpeedColor);
                    }
                }
            }

            OrderMenuPatch.RefreshCustomOrderStates();
        }

        private void CycleBattleSpeedPreset(DelegateYourCharacterSettings settings)
        {
            List<float> presets = GetSpeedPresets(settings?.BattleSpeedMultiplier ?? 3.0f);
            float current = GetConfiguredSpeedMultiplier(settings);

            int currentIndex = -1;
            for (int i = 0; i < presets.Count; i++)
            {
                if (Math.Abs(presets[i] - current) < 0.05f)
                {
                    currentIndex = i;
                    break;
                }

                if (presets[i] < current)
                    currentIndex = i;
            }

            int nextIndex = (currentIndex + 1) % presets.Count;
            SelectBattleSpeedFromUI(presets[nextIndex]);
        }

        public void SelectManualFormationFromUI(Formation formation, FormationClass? fallbackClass)
        {
            _battleFormationOverride = formation;
            _battleFormationClassOverride = fallbackClass;

            DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
            if (_isPlayerDelegated && _playerAgent != null && _playerAgent.IsActive())
            {
                Team playerTeam = _playerAgent.Team ?? Mission?.PlayerTeam;
                if (playerTeam != null && !IsNoFormationCombat(playerTeam))
                {
                    Formation targetFormation = ResolveTargetFormation(playerTeam, _playerAgent, settings, out _);
                    ApplyFormationToDelegatedAgent(playerTeam, targetFormation);

                    _playerAgent.ResetEnemyCaches();
                    _playerAgent.InvalidateTargetAgent();
                    _playerAgent.ForceAiBehaviorSelection();

                    if (settings != null && settings.ShowStatusMessages)
                    {
                        string label = targetFormation != null
                            ? FormationResolver.FormatClassName(targetFormation.RepresentativeClass)
                            : "Free";
                        DisplayMessage($"[Delegate Your Character] Formation -> {label}", InfoColor);
                    }
                }
            }
            else if (settings != null && settings.ShowStatusMessages)
            {
                if (formation == null && !fallbackClass.HasValue)
                {
                    DisplayMessage("[Delegate Your Character] Target formation -> Auto", InfoColor);
                }
                else
                {
                    string label = formation != null
                        ? FormationResolver.FormatClassName(formation.RepresentativeClass)
                        : FormationResolver.FormatClassName(fallbackClass.Value);
                    string aiKey = settings.ToggleAIControlKey?.SelectedValue ?? "F10";
                    DisplayMessage(
                        $"[Delegate Your Character] Target formation -> {label} (press {aiKey} to delegate)",
                        InfoColor);
                }
            }

            OrderMenuPatch.RefreshCustomOrderStates();
        }

        public bool IsSelectedFormationChoice(Formation formation, FormationClass? fallbackClass)
        {
            if (formation == null && !fallbackClass.HasValue)
                return _battleFormationOverride == null && !_battleFormationClassOverride.HasValue;

            if (formation != null)
                return _battleFormationOverride == formation;

            return _battleFormationOverride == null && _battleFormationClassOverride == fallbackClass;
        }

        public FormationClass? GetSelectedFormationClassForUI()
        {
            return _battleFormationOverride?.RepresentativeClass ?? _battleFormationClassOverride;
        }

        public string GetFormationMenuButtonLabel()
        {
            if (_battleFormationOverride != null)
                return $"Role: {FormationResolver.FormatClassName(_battleFormationOverride.RepresentativeClass)}";

            if (_battleFormationClassOverride.HasValue)
                return $"Role: {FormationResolver.FormatClassName(_battleFormationClassOverride.Value)}";

            return "Role: Auto";
        }

        private void HandleToggleDelegationInput(
            DelegateYourCharacterSettings settings,
            Agent currentMain,
            bool combatAllowed)
        {
            if (_isPlayerDelegated)
            {
                _tournamentKeepDelegated = false;
                DisablePlayerDelegation(settings, isManual: true);
            }
            else if (!combatAllowed)
            {
                if (settings.ShowStatusMessages)
                {
                    DisplayMessage("[Delegate Your Character] No active enemies in scene", RestoreColor);
                }
            }
            else
            {
                if (IsPersistAcrossPhasesActive(settings))
                {
                    _tournamentKeepDelegated = true;
                    _lastAutoResumedAgent = currentMain;
                }

                EnablePlayerDelegation(settings, isAutoResume: false);
            }
        }

        private void EnablePlayerDelegation(DelegateYourCharacterSettings settings, bool isAutoResume)
        {
            Agent mainAgent = Mission.MainAgent;
            if (mainAgent == null || !mainAgent.IsActive())
                return;

            if (settings.RequireActiveEnemies && !HasActiveEnemiesInScene(mainAgent))
                return;

            Team playerTeam = mainAgent.Team ?? Mission.PlayerTeam;
            bool noFormationMode = IsNoFormationCombat(playerTeam);

            _playerAgent = mainAgent;
            _originalFormationBeforeDelegate = mainAgent.Formation;
            _wasCaptainBeforeDelegate = !noFormationMode && mainAgent.Formation != null && mainAgent.Formation.Captain == mainAgent;

            // Switch to AI controller first so AgentHumanAILogic / AgentCommonAILogic attach HumanAIComponent & CommonAIComponent
            _playerAgent.Controller = AgentControllerType.AI;
            _playerAgent.CommonAIComponent?.Initialize();
            _playerAgent.SetIsAIPaused(false);

            if (_playerAgent.MountAgent != null && _playerAgent.MountAgent.IsActive())
                _playerAgent.MountAgent.SetIsAIPaused(false);

            _playerAgent.SetWatchState(Agent.WatchState.Alarmed);
            _playerAgent.SetAutomaticTargetSelection(true);
            _playerAgent.DisableScriptedMovement();
            _playerAgent.DisableScriptedCombatMovement();
            _playerAgent.MovementInputVector = Vec2.Zero;
            _playerAgent.MovementFlags = (Agent.MovementControlFlag)0;
            _playerAgent.EventControlFlags = (Agent.EventControlFlag)0;
            _playerAgent.SetMaximumSpeedLimit(-1f, false);

            string statusLabel;
            string reason;

            if (noFormationMode)
            {
                FormationClass equipClass = FormationResolver.DetermineFormationClassFromEquipment(_playerAgent);
                statusLabel = FormationResolver.FormatClassName(equipClass);
                if (_isTournamentMission)
                    reason = isAutoResume ? "Tournament Auto-Resume" : "Tournament / Equipment";
                else if (_isHideoutMission)
                    reason = isAutoResume ? "Hideout Auto-Resume" : "Hideout Duel / Equipment";
                else
                    reason = isAutoResume ? "Phase Auto-Resume" : "Equipment";
            }
            else
            {
                if (_preBattleAssignedFormation == null)
                    TryCaptureCaptainFormation(playerTeam, mainAgent);

                Formation targetFormation = ResolveTargetFormation(playerTeam, mainAgent, settings, out reason);
                if (isAutoResume)
                    reason = $"{reason} (Auto-Resume)";
                ApplyFormationToDelegatedAgent(playerTeam, targetFormation);

                statusLabel = targetFormation != null
                    ? FormationResolver.FormatClassName(targetFormation.RepresentativeClass)
                    : "Free";
            }

            _playerAgent.ResetEnemyCaches();
            _playerAgent.InvalidateTargetAgent();

            PlayerAIIntelligencePatch.EnsureDifficultyModifierPatched(
                SubModule.HarmonyInstance,
                MissionGameModels.Current?.AgentStatCalculateModel);

            _activeDelegatedAgent = _playerAgent;
            _isPlayerDelegated = true;
            _lastMaximizeAIIntelligence = settings.MaximizePlayerAIIntelligence;

            _playerAgent.UpdateAgentStats();
            _playerAgent.ForceAiBehaviorSelection();

            EnsureCameraFollowsPlayer(_playerAgent);

            float targetSpeed = GetConfiguredSpeedMultiplier(settings);
            bool enabledSpeed = false;
            if (targetSpeed > 1.05f)
            {
                BattleSpeedController.Enable(Mission, targetSpeed);
                enabledSpeed = true;
            }
            else if (BattleSpeedController.IsActive)
            {
                BattleSpeedController.Disable(Mission);
            }

            OrderMenuPatch.RefreshCustomOrderStates();

            if (settings.ShowStatusMessages)
            {
                DisplayMessage($"[Delegate Your Character] ON -> {statusLabel} [{reason}]", InfoColor);
                if (enabledSpeed)
                {
                    DisplayMessage(
                        $"[Delegate Your Character] Battle Speed: {FormatSpeedMultiplier(BattleSpeedController.CurrentMultiplier)}{(isAutoResume ? " (Auto-resumed)" : "")}",
                        SpeedColor);
                }
            }
        }

        private Formation ResolveTargetFormation(
            Team playerTeam,
            Agent agent,
            DelegateYourCharacterSettings settings,
            out string reason)
        {
            if (_battleFormationOverride != null &&
                _battleFormationOverride.Team == playerTeam &&
                _battleFormationOverride.CountOfUnits > 0)
            {
                reason = "Manual Menu";
                return _battleFormationOverride;
            }

            if (_battleFormationClassOverride.HasValue)
            {
                reason = $"Manual Menu ({FormationResolver.FormatClassName(_battleFormationClassOverride.Value)})";
                return FormationResolver.FindBestMatchingFormation(playerTeam, _battleFormationClassOverride.Value);
            }

            return FormationResolver.ResolveFormation(
                playerTeam,
                agent,
                _preBattleAssignedFormation,
                settings,
                out reason);
        }

        private void ApplyFormationToDelegatedAgent(Team playerTeam, Formation targetFormation)
        {
            _playerAgent.SetDetachableFromFormation(true);

            if (targetFormation != null && _playerAgent.Formation != targetFormation)
            {
                _playerAgent.Formation = targetFormation;
            }

            if (playerTeam.HasTeamAi)
            {
                ActivateDelegateCommandForAllFormations(playerTeam, targetFormation);

                if (targetFormation != null && targetFormation.AI != null && !targetFormation.IsAIControlled)
                {
                    _formationsDelegatedByMod.Add(targetFormation);
                    targetFormation.SetControlledByAI(true, false);
                }
            }
            else if (playerTeam.PlayerOrderController != null && (playerTeam.IsPlayerGeneral || playerTeam.IsPlayerSergeant))
            {
                playerTeam.PlayerOrderController.SelectAllFormations(false);
                playerTeam.PlayerOrderController.SetOrder(OrderType.Charge);
            }

            if (targetFormation != null)
            {
                _playerAgent.HumanAIComponent?.RefreshBehaviorValues(
                    targetFormation.GetReadonlyMovementOrderReference().OrderEnum,
                    targetFormation.ArrangementOrder.OrderEnum);
                _playerAgent.SetFiringOrder(targetFormation.FiringOrder.OrderEnum);
                _playerAgent.SetRidingOrder(targetFormation.RidingOrder.OrderEnum);

                if (targetFormation.TargetFormation != null)
                    _playerAgent.SetTargetFormationIndex(targetFormation.TargetFormation.Index);

                _playerAgent.UpdateFormationOrders();
                _playerAgent.ForceUpdateCachedAndFormationValues(false, false);
            }
        }

        private void DisablePlayerDelegation(DelegateYourCharacterSettings settings, bool isManual, string reasonMessage = null)
        {
            _isPlayerDelegated = false;
            _activeDelegatedAgent = null;

            Team playerTeam = _playerAgent?.Team ?? Mission?.PlayerTeam;
            bool noFormationMode = IsNoFormationCombat(playerTeam);

            if (_playerAgent != null && _playerAgent.IsActive())
            {
                _playerAgent.Controller = AgentControllerType.Player;
                _playerAgent.UpdateAgentStats();

                if (Mission != null && Mission.MainAgent != _playerAgent)
                    Mission.MainAgent = _playerAgent;

                if (!noFormationMode &&
                    _wasCaptainBeforeDelegate &&
                    _originalFormationBeforeDelegate != null &&
                    playerTeam != null &&
                    _originalFormationBeforeDelegate.Team == playerTeam)
                {
                    if (_playerAgent.Formation != _originalFormationBeforeDelegate)
                        _playerAgent.Formation = _originalFormationBeforeDelegate;
                    _originalFormationBeforeDelegate.Captain = _playerAgent;
                }

                EnsureCameraFollowsPlayer(_playerAgent);
            }

            if (isManual && settings != null && settings.DisableDelegateCommandOnReturn)
            {
                RestoreDelegateCommand();
            }

            _formationsDelegatedByMod.Clear();

            if (BattleSpeedController.IsActive)
            {
                BattleSpeedController.Disable(Mission);
            }

            OrderMenuPatch.RefreshCustomOrderStates();

            if (settings != null && settings.ShowStatusMessages)
            {
                string msg = !string.IsNullOrEmpty(reasonMessage)
                    ? $"[Delegate Your Character] OFF -> {reasonMessage}"
                    : "[Delegate Your Character] OFF -> Manual control restored";
                DisplayMessage(msg, RestoreColor);
            }
        }

        private void ActivateDelegateCommandForAllFormations(Team playerTeam, Formation targetFormation)
        {
            _formationsDelegatedByMod.Clear();

            OrderController orderController = playerTeam.PlayerOrderController;
            foreach (Formation formation in playerTeam.FormationsIncludingEmpty)
            {
                if (formation == null || formation.AI == null)
                    continue;

                bool hasUnitsOrTarget = formation.CountOfUnits > 0 || formation == targetFormation;
                if (!hasUnitsOrTarget)
                    continue;

                bool controllable = playerTeam.IsPlayerGeneral ||
                                    formation == targetFormation ||
                                    (orderController != null && orderController.IsFormationSelectable(formation));

                if (!controllable)
                    continue;

                if (!formation.IsAIControlled)
                    _formationsDelegatedByMod.Add(formation);
            }

            if (orderController != null && (playerTeam.IsPlayerGeneral || playerTeam.IsPlayerSergeant))
            {
                orderController.SelectAllFormations(false);
                orderController.SetOrder(OrderType.AIControlOn);
            }

            foreach (Formation formation in _formationsDelegatedByMod)
            {
                if (formation.AI != null && !formation.IsAIControlled)
                    formation.SetControlledByAI(true, false);
            }
        }

        private void RestoreDelegateCommand()
        {
            if (Mission?.PlayerTeam == null || _formationsDelegatedByMod.Count == 0)
                return;

            foreach (Formation formation in _formationsDelegatedByMod)
            {
                if (formation != null &&
                    formation.Team == Mission.PlayerTeam &&
                    formation.AI != null &&
                    formation.IsAIControlled)
                {
                    formation.SetControlledByAI(false, false);
                }
            }
        }

        private void DetectTournamentMission()
        {
            if (Mission == null)
                return;

            _tournamentChecked = true;
            _isTournamentMission = false;
            _isHideoutMission = false;

            if (Mission.MissionBehaviors == null)
                return;

            bool isArena = Mission.CombatType == Mission.MissionCombatType.ArenaCombat;
            foreach (MissionBehavior behavior in Mission.MissionBehaviors)
            {
                if (behavior == null)
                    continue;

                string typeName = behavior.GetType().Name;
                if (isArena && typeName.IndexOf("Tournament", StringComparison.OrdinalIgnoreCase) >= 0)
                    _isTournamentMission = true;

                // HideoutMissionController / HideoutAmbushMissionController (SandBox)
                if (typeName.IndexOf("Hideout", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    typeName.IndexOf("MissionController", StringComparison.OrdinalIgnoreCase) >= 0)
                    _isHideoutMission = true;
            }
        }

        private bool IsPersistAcrossPhasesActive(DelegateYourCharacterSettings settings)
        {
            if (settings == null)
                return false;

            if (_isTournamentMission)
                return settings.PersistAcrossTournamentRounds;

            if (_isHideoutMission)
                return settings.PersistIntoHideoutBossFight;

            return settings.PersistAcrossMultiPhaseFights;
        }

        private bool IsCombatModeActive()
        {
            if (Mission == null)
                return false;

            switch (Mission.Mode)
            {
                case MissionMode.Battle:
                case MissionMode.Duel:
                case MissionMode.Stealth:
                case MissionMode.Tournament:
                    return true;
                default:
                    return false;
            }
        }

        private bool HasActiveEnemiesInScene(Agent referenceAgent)
        {
            if (Mission?.Agents == null)
                return false;

            bool hasActiveRef = referenceAgent != null && referenceAgent.IsActive();
            Team playerTeam = (referenceAgent?.Team != null && referenceAgent.Team.IsValid)
                ? referenceAgent.Team
                : Mission.PlayerTeam;
            bool hasValidPlayerTeam = playerTeam != null && playerTeam.IsValid;

            foreach (Agent agent in Mission.Agents)
            {
                if (agent == null ||
                    agent == referenceAgent ||
                    !agent.IsActive() ||
                    !agent.IsHuman ||
                    agent.State != AgentState.Active)
                {
                    continue;
                }

                if (hasActiveRef && agent.IsEnemyOf(referenceAgent))
                    return true;

                if (hasValidPlayerTeam && agent.Team != null && agent.Team.IsValid && agent.Team.IsEnemyOf(playerTeam))
                    return true;
            }

            return false;
        }

        private bool IsNoFormationCombat(Team playerTeam)
        {
            return Mission == null ||
                   Mission.CombatType == Mission.MissionCombatType.ArenaCombat ||
                   _isTournamentMission ||
                   Mission.Mode == MissionMode.Duel ||
                   playerTeam == null ||
                   !playerTeam.IsValid;
        }

        private void CapturePreBattleFormation()
        {
            Team playerTeam = Mission?.PlayerTeam;
            Agent mainAgent = Mission?.MainAgent;
            if (playerTeam == null || !playerTeam.IsValid || mainAgent == null)
                return;

            if (TryCaptureCaptainFormation(playerTeam, mainAgent))
                return;

            if (_hadPreBattleDeployment && FormationResolver.IsRegularPlayerFormation(playerTeam, mainAgent.Formation))
            {
                _preBattleAssignedFormation = mainAgent.Formation;
            }
        }

        private bool TryCaptureCaptainFormation(Team playerTeam, Agent mainAgent)
        {
            foreach (Formation formation in playerTeam.FormationsIncludingEmpty)
            {
                if (FormationResolver.IsRegularPlayerFormation(playerTeam, formation) && formation.Captain == mainAgent)
                {
                    _preBattleAssignedFormation = formation;
                    return true;
                }
            }

            return false;
        }

        private bool IsGameplayInputActive()
        {
            if (!IsCombatModeActive())
                return false;

            if (!ScreenManager.IsWindowFocused || Input.IsOnScreenKeyboardActive)
                return false;

            if (!(ScreenManager.TopScreen is MissionScreen missionScreen))
                return false;

            return ScreenManager.FocusedLayer == null ||
                   ScreenManager.FocusedLayer == missionScreen.SceneLayer ||
                   OrderMenuPatch.IsOrderMenuOpenAndNotTransferring();
        }

        private static void EnsureCameraFollowsPlayer(Agent agent)
        {
            if (agent == null || !agent.IsActive())
                return;

            if (Mission.Current != null && Mission.Current.MainAgent != agent)
                Mission.Current.MainAgent = agent;

            if (ScreenManager.TopScreen is MissionScreen missionScreen)
                missionScreen.SetAgentToFollow(agent);
        }

        private static void DisplayMessage(string text, Color color)
        {
            InformationManager.DisplayMessage(new InformationMessage(text, color));
        }

        protected override void OnEndMission()
        {
            base.OnEndMission();
            Cleanup();
        }

        public override void OnRemoveBehavior()
        {
            base.OnRemoveBehavior();
            Cleanup();
        }

        private void Cleanup()
        {
            BattleSpeedController.Reset(Mission);
            _isPlayerDelegated = false;
            _activeDelegatedAgent = null;
            if (ReferenceEquals(Current, this))
                Current = null;
            _playerAgent = null;
            _preBattleAssignedFormation = null;
            _originalFormationBeforeDelegate = null;
            _wasCaptainBeforeDelegate = false;
            _battleFormationOverride = null;
            _battleFormationClassOverride = null;
            _battleSpeedOverride = null;
            _lastObservedMcmSpeed = -1f;
            _formationsDelegatedByMod.Clear();
            _tournamentChecked = false;
            _isTournamentMission = false;
            _isHideoutMission = false;
            _tournamentKeepDelegated = false;
            _tournamentAutoResumeDelay = 0f;
            _lastAutoResumedAgent = null;
        }
    }
}
