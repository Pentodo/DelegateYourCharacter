using System;
using System.Collections.Generic;
using DelegateYourCharacter.Behaviors;
using DelegateYourCharacter.Logic;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;

namespace DelegateYourCharacter.OrderUI
{
    internal interface ICustomStateVisualOrder
    {
        OrderState GetCustomActiveState();
    }

    internal sealed class DelegateCharacterVisualOrder : VisualOrder, ICustomStateVisualOrder
    {
        public DelegateCharacterVisualOrder() : base("dyc_delegate_character")
        {
        }

        protected override string GetIconId()
        {
            return DelegateYourCharacterMissionBehavior.Current?.IsPlayerDelegated == true
                ? "order_toggle_ai_active"
                : "order_toggle_ai";
        }

        public override TextObject GetName(OrderController orderController)
        {
            return DelegateYourCharacterMissionBehavior.Current?.IsPlayerDelegated == true
                ? new TextObject("Delegate Character On")
                : new TextObject("Delegate Character Off");
        }

        public override bool IsTargeted() => false;

        public override void ExecuteOrder(OrderController orderController, VisualOrderExecutionParameters executionParameters)
        {
            DelegateYourCharacterMissionBehavior.Current?.ToggleDelegationFromUI();
        }

        protected override bool? OnGetFormationHasOrder(Formation formation) => null;

        public OrderState GetCustomActiveState()
        {
            DelegateYourCharacterMissionBehavior behavior = DelegateYourCharacterMissionBehavior.Current;
            if (behavior == null || !behavior.CanUseCombatControls())
                return OrderState.Disabled;

            return behavior.IsPlayerDelegated ? OrderState.Active : OrderState.Default;
        }
    }

    internal sealed class DelegateCharacterVisualOrderSet : VisualOrderSet
    {
        private readonly DelegateCharacterVisualOrder _order;
        private bool _isInitializing = true;

        public DelegateCharacterVisualOrderSet()
        {
            _order = new DelegateCharacterVisualOrder();
            AddOrder(_order);
            _isInitializing = false;
        }

        public override string StringId => "dyc_set_delegate";
        public override string IconId => _order.IconId;
        public override bool IsSoloOrder => !_isInitializing;

        public override TextObject GetName(OrderController orderController) => _order.GetName(orderController);
    }

    internal sealed class BattleSpeedChoiceVisualOrder : VisualOrder, ICustomStateVisualOrder
    {
        private readonly float _multiplier;
        private readonly string _iconId;
        private readonly string _displayName;

        public BattleSpeedChoiceVisualOrder(float multiplier)
            : base($"dyc_speed_{(int)Math.Round(multiplier * 10f)}")
        {
            _multiplier = multiplier;
            _displayName = DelegateYourCharacterMissionBehavior.FormatSpeedMultiplier(multiplier);
            _iconId = GetIconForSpeed(multiplier);
        }

        protected override string GetIconId() => _iconId;

        public override TextObject GetName(OrderController orderController) => new TextObject(_displayName);

        public override bool IsTargeted() => false;

        public override void ExecuteOrder(OrderController orderController, VisualOrderExecutionParameters executionParameters)
        {
            DelegateYourCharacterMissionBehavior.Current?.SelectBattleSpeedFromUI(_multiplier);
        }

        protected override bool? OnGetFormationHasOrder(Formation formation) => null;

        public OrderState GetCustomActiveState()
        {
            DelegateYourCharacterMissionBehavior behavior = DelegateYourCharacterMissionBehavior.Current;
            if (behavior == null)
                return OrderState.Disabled;

            return behavior.IsSelectedSpeedChoice(_multiplier)
                ? OrderState.Active
                : OrderState.Default;
        }

        internal static string GetIconForSpeed(float multiplier)
        {
            if (multiplier <= 1.05f)
                return "order_movement_stop";

            if (multiplier < 4.95f)
                return "order_movement_advance";

            return "order_movement_charge";
        }
    }

    internal sealed class BattleSpeedVisualOrderSet : VisualOrderSet
    {
        public override string StringId => "dyc_set_speed";

        public override string IconId
        {
            get
            {
                float speed = DelegateYourCharacterMissionBehavior.Current?.GetConfiguredSpeedMultiplier() ?? 1.0f;
                return BattleSpeedChoiceVisualOrder.GetIconForSpeed(speed);
            }
        }

        public override bool IsSoloOrder => false;

        public override TextObject GetName(OrderController orderController)
        {
            string label = DelegateYourCharacterMissionBehavior.Current?.GetSpeedMenuButtonLabel() ?? "Speed: 1x";
            return new TextObject(label);
        }

        public void RebuildOrders(float mcmMultiplier)
        {
            ClearOrders();
            foreach (float preset in DelegateYourCharacterMissionBehavior.GetSpeedPresets(mcmMultiplier))
            {
                AddOrder(new BattleSpeedChoiceVisualOrder(preset));
            }

            AddOrder(new ReturnVisualOrder());
        }
    }

    internal sealed class PlayerFormationChoiceVisualOrder : VisualOrder, ICustomStateVisualOrder
    {
        internal const string AutoIconId = "order_toggle_transfer";

        private readonly Formation _formation;
        private readonly FormationClass? _fallbackClass;
        private readonly string _iconId;
        private readonly string _displayName;

        public PlayerFormationChoiceVisualOrder(Formation formation, FormationClass? fallbackClass)
            : base(BuildId(formation, fallbackClass))
        {
            _formation = formation;
            _fallbackClass = fallbackClass;

            if (formation != null)
            {
                FormationClass repClass = formation.RepresentativeClass;
                _iconId = GetIconForFormationClass(repClass);
                _displayName = $"{formation.Index + 1}: {FormationResolver.FormatClassName(repClass)}";
            }
            else if (fallbackClass.HasValue)
            {
                _iconId = GetIconForFormationClass(fallbackClass.Value);
                _displayName = FormationResolver.FormatClassName(fallbackClass.Value);
            }
            else
            {
                _iconId = AutoIconId;
                _displayName = "Auto";
            }
        }

        protected override string GetIconId() => _iconId;

        public override TextObject GetName(OrderController orderController) => new TextObject(_displayName);

        public override bool IsTargeted() => false;

        public override void ExecuteOrder(OrderController orderController, VisualOrderExecutionParameters executionParameters)
        {
            DelegateYourCharacterMissionBehavior.Current?.SelectManualFormationFromUI(_formation, _fallbackClass);
        }

        protected override bool? OnGetFormationHasOrder(Formation formation) => null;

        public OrderState GetCustomActiveState()
        {
            DelegateYourCharacterMissionBehavior behavior = DelegateYourCharacterMissionBehavior.Current;
            if (behavior == null)
                return OrderState.Disabled;

            return behavior.IsSelectedFormationChoice(_formation, _fallbackClass)
                ? OrderState.Active
                : OrderState.Default;
        }

        private static string BuildId(Formation formation, FormationClass? fallbackClass)
        {
            if (formation != null)
                return $"dyc_form_{formation.Index}";

            if (fallbackClass.HasValue)
                return $"dyc_class_{fallbackClass.Value}";

            return "dyc_form_auto";
        }

        internal static string GetIconForFormationClass(FormationClass formationClass)
        {
            switch (formationClass)
            {
                case FormationClass.Ranged:
                case FormationClass.Skirmisher:
                    return "order_toggle_fire";
                case FormationClass.Cavalry:
                case FormationClass.LightCavalry:
                case FormationClass.HeavyCavalry:
                    return "order_toggle_mount";
                case FormationClass.HorseArcher:
                    return "order_movement_skirmish";
                default:
                    return "order_form_close";
            }
        }
    }

    internal sealed class PlayerFormationVisualOrderSet : VisualOrderSet
    {
        public override string StringId => "dyc_set_player_formation";

        public override string IconId
        {
            get
            {
                FormationClass? selectedClass = DelegateYourCharacterMissionBehavior.Current?.GetSelectedFormationClassForUI();
                return selectedClass.HasValue
                    ? PlayerFormationChoiceVisualOrder.GetIconForFormationClass(selectedClass.Value)
                    : PlayerFormationChoiceVisualOrder.AutoIconId;
            }
        }

        public override bool IsSoloOrder => false;

        public override TextObject GetName(OrderController orderController)
        {
            string label = DelegateYourCharacterMissionBehavior.Current?.GetFormationMenuButtonLabel() ?? "Player Role";
            return new TextObject(label);
        }

        public void RebuildOrders(Team playerTeam)
        {
            ClearOrders();
            AddOrder(new PlayerFormationChoiceVisualOrder(null, null));

            int addedFormations = 0;
            if (playerTeam != null && playerTeam.IsValid)
            {
                List<Formation> regularFormations = new List<Formation>();
                foreach (Formation formation in playerTeam.FormationsIncludingEmpty)
                {
                    if (FormationResolver.IsRegularPlayerFormation(playerTeam, formation) && formation.CountOfUnits > 0)
                    {
                        regularFormations.Add(formation);
                    }
                }

                regularFormations.Sort((a, b) => a.Index.CompareTo(b.Index));

                // Reserve F1 for Auto and F9 for Return, leaving up to 7 slots (F2..F8) for active formations
                foreach (Formation formation in regularFormations)
                {
                    if (addedFormations >= 7)
                        break;

                    AddOrder(new PlayerFormationChoiceVisualOrder(formation, null));
                    addedFormations++;
                }
            }

            if (addedFormations == 0)
            {
                AddOrder(new PlayerFormationChoiceVisualOrder(null, FormationClass.Infantry));
                AddOrder(new PlayerFormationChoiceVisualOrder(null, FormationClass.Ranged));
                AddOrder(new PlayerFormationChoiceVisualOrder(null, FormationClass.Cavalry));
                AddOrder(new PlayerFormationChoiceVisualOrder(null, FormationClass.HorseArcher));
            }

            AddOrder(new ReturnVisualOrder());
        }
    }
}
