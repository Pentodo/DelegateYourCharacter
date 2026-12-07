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
        private static readonly Color InfoColor = new Color(0.35f, 0.88f, 0.55f, 1.0f);
        private static readonly Color RestoreColor = new Color(0.92f, 0.78f, 0.35f, 1.0f);
        private static readonly Color SpeedColor = new Color(0.45f, 0.80f, 1.0f, 1.0f);

        private static Agent _activeDelegatedAgent;

        public static bool IsDelegatedPlayerAgent(Agent agent)
        {
            return agent != null && ReferenceEquals(agent, _activeDelegatedAgent);
        }

        private Agent _playerAgent;
        private bool _isPlayerDelegated;
        private bool _lastMaximizeAIIntelligence;
        private bool _hadPreBattleDeployment;
        private Formation _preBattleAssignedFormation;
        private Formation _originalFormationBeforeDelegate;
        private bool _wasCaptainBeforeDelegate;
        private readonly HashSet<Formation> _formationsDelegatedByMod = new HashSet<Formation>();

        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

        public override void AfterStart()
        {
            base.AfterStart();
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

            DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
            if (settings == null || !settings.EnableMod)
            {
                if (_isPlayerDelegated)
                    DisablePlayerDelegation(settings);
                if (BattleSpeedController.IsActive)
                    BattleSpeedController.Disable(Mission);
                return;
            }

            if (_isPlayerDelegated && (_playerAgent == null || !_playerAgent.IsActive()))
            {
                _isPlayerDelegated = false;
                _activeDelegatedAgent = null;
                _formationsDelegatedByMod.Clear();
                if (BattleSpeedController.IsActive)
                    BattleSpeedController.Disable(Mission);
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

            if (MissionState.Current != null && MissionState.Current.Paused)
                return;

            BattleSpeedController.UpdateMultiplier(Mission, settings.BattleSpeedMultiplier);

            if (!IsGameplayInputActive())
                return;

            if (KeyBindingHelper.TryParseKey(settings.ToggleAIControlKey?.SelectedValue, out InputKey aiKey) &&
                Input.IsKeyPressed(aiKey))
            {
                TogglePlayerDelegation(settings);
            }

            if (KeyBindingHelper.TryParseKey(settings.ToggleBattleSpeedKey?.SelectedValue, out InputKey speedKey) &&
                Input.IsKeyPressed(speedKey))
            {
                bool active = BattleSpeedController.Toggle(Mission, settings.BattleSpeedMultiplier);
                if (settings.ShowStatusMessages)
                {
                    string msg = active
                        ? $"[Delegate Your Character] Battle Speed: {BattleSpeedController.CurrentMultiplier:0.0}x"
                        : "[Delegate Your Character] Battle Speed: 1.0x (Normal)";
                    DisplayMessage(msg, SpeedColor);
                }
            }
        }

        private void TogglePlayerDelegation(DelegateYourCharacterSettings settings)
        {
            if (_isPlayerDelegated)
                DisablePlayerDelegation(settings);
            else
                EnablePlayerDelegation(settings);
        }

        private void EnablePlayerDelegation(DelegateYourCharacterSettings settings)
        {
            Agent mainAgent = Mission.MainAgent;
            Team playerTeam = Mission.PlayerTeam;
            if (mainAgent == null || !mainAgent.IsActive() || playerTeam == null)
                return;

            _playerAgent = mainAgent;
            _originalFormationBeforeDelegate = mainAgent.Formation;
            _wasCaptainBeforeDelegate = mainAgent.Formation != null && mainAgent.Formation.Captain == mainAgent;

            if (_preBattleAssignedFormation == null)
                TryCaptureCaptainFormation(playerTeam, mainAgent);

            Formation targetFormation = FormationResolver.ResolveFormation(
                playerTeam,
                mainAgent,
                _preBattleAssignedFormation,
                settings,
                out string reason);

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
            _playerAgent.SetDetachableFromFormation(true);

            if (targetFormation != null && _playerAgent.Formation != targetFormation)
            {
                _playerAgent.Formation = targetFormation;
            }

            ActivateDelegateCommandForAllFormations(playerTeam, targetFormation);

            if (targetFormation != null && !targetFormation.IsAIControlled)
            {
                _formationsDelegatedByMod.Add(targetFormation);
                targetFormation.SetControlledByAI(true, false);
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

            if (settings.ShowStatusMessages)
            {
                string formLabel = targetFormation != null
                    ? FormationResolver.FormatClassName(targetFormation.RepresentativeClass)
                    : "None";
                DisplayMessage($"[Delegate Your Character] ON -> {formLabel} [{reason}]", InfoColor);
            }
        }

        private void DisablePlayerDelegation(DelegateYourCharacterSettings settings)
        {
            _isPlayerDelegated = false;
            _activeDelegatedAgent = null;

            if (_playerAgent != null && _playerAgent.IsActive())
            {
                _playerAgent.Controller = AgentControllerType.Player;
                _playerAgent.UpdateAgentStats();

                if (Mission != null && Mission.MainAgent != _playerAgent)
                    Mission.MainAgent = _playerAgent;

                if (_wasCaptainBeforeDelegate &&
                    _originalFormationBeforeDelegate != null &&
                    Mission?.PlayerTeam != null &&
                    _originalFormationBeforeDelegate.Team == Mission.PlayerTeam)
                {
                    if (_playerAgent.Formation != _originalFormationBeforeDelegate)
                        _playerAgent.Formation = _originalFormationBeforeDelegate;
                    _originalFormationBeforeDelegate.Captain = _playerAgent;
                }

                EnsureCameraFollowsPlayer(_playerAgent);
            }

            if (settings != null && settings.DisableDelegateCommandOnReturn)
            {
                RestoreDelegateCommand();
            }

            _formationsDelegatedByMod.Clear();

            if (settings != null && settings.DisableSpeedOnManualReturn && BattleSpeedController.IsActive)
            {
                BattleSpeedController.Disable(Mission);
            }

            if (settings != null && settings.ShowStatusMessages)
            {
                DisplayMessage("[Delegate Your Character] OFF -> Manual control restored", RestoreColor);
            }
        }

        private void ActivateDelegateCommandForAllFormations(Team playerTeam, Formation targetFormation)
        {
            _formationsDelegatedByMod.Clear();

            OrderController orderController = playerTeam.PlayerOrderController;
            foreach (Formation formation in playerTeam.FormationsIncludingEmpty)
            {
                if (formation == null)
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
                if (!formation.IsAIControlled)
                    formation.SetControlledByAI(true, false);
            }
        }

        private void RestoreDelegateCommand()
        {
            if (Mission?.PlayerTeam == null || _formationsDelegatedByMod.Count == 0)
                return;

            foreach (Formation formation in _formationsDelegatedByMod)
            {
                if (formation != null && formation.Team == Mission.PlayerTeam && formation.IsAIControlled)
                {
                    formation.SetControlledByAI(false, false);
                }
            }
        }

        private void CapturePreBattleFormation()
        {
            Team playerTeam = Mission?.PlayerTeam;
            Agent mainAgent = Mission?.MainAgent;
            if (playerTeam == null || mainAgent == null)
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
            if (Mission == null || Mission.Mode != MissionMode.Battle)
                return false;

            if (!ScreenManager.IsWindowFocused || Input.IsOnScreenKeyboardActive)
                return false;

            if (!(ScreenManager.TopScreen is MissionScreen missionScreen))
                return false;

            return ScreenManager.FocusedLayer == null || ScreenManager.FocusedLayer == missionScreen.SceneLayer;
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
            _playerAgent = null;
            _preBattleAssignedFormation = null;
            _originalFormationBeforeDelegate = null;
            _wasCaptainBeforeDelegate = false;
            _formationsDelegatedByMod.Clear();
        }
    }
}
