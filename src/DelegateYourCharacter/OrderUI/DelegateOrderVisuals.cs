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

    internal sealed class BattleSpeedVisualOrder : VisualOrder, ICustomStateVisualOrder
    {
        public BattleSpeedVisualOrder() : base("dyc_battle_speed")
        {
        }

        protected override string GetIconId() => "order_movement_charge";

        public override TextObject GetName(OrderController orderController)
        {
            return BattleSpeedController.IsActive
                ? new TextObject($"Speed {BattleSpeedController.CurrentMultiplier:0.0}x")
                : new TextObject("Battle Speed");
        }

        public override bool IsTargeted() => false;

        public override void ExecuteOrder(OrderController orderController, VisualOrderExecutionParameters executionParameters)
        {
            DelegateYourCharacterMissionBehavior.Current?.ToggleSpeedFromUI();
        }

        protected override bool? OnGetFormationHasOrder(Formation formation) => null;

        public OrderState GetCustomActiveState()
        {
            DelegateYourCharacterMissionBehavior behavior = DelegateYourCharacterMissionBehavior.Current;
            if (behavior == null || !behavior.CanUseCombatControls())
                return OrderState.Disabled;

            return BattleSpeedController.IsActive ? OrderState.Active : OrderState.Default;
        }
    }

    internal sealed class BattleSpeedVisualOrderSet : VisualOrderSet
    {
        private readonly BattleSpeedVisualOrder _order;
        private bool _isInitializing = true;

        public BattleSpeedVisualOrderSet()
        {
            _order = new BattleSpeedVisualOrder();
            AddOrder(_order);
            _isInitializing = false;
        }

        public override string StringId => "dyc_set_speed";
        public override string IconId => _order.IconId;
        public override bool IsSoloOrder => !_isInitializing;

        public override TextObject GetName(OrderController orderController) => _order.GetName(orderController);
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
