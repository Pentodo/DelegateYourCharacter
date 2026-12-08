using System;
using System.Reflection;
using DelegateYourCharacter.Behaviors;
using DelegateYourCharacter.OrderUI;
using DelegateYourCharacter.Settings;
using HarmonyLib;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;

namespace DelegateYourCharacter.Patches
{
    internal static class OrderMenuPatch
    {
        private static readonly MethodInfo UpdateOrderShortcutsMethod =
            AccessTools.Method(typeof(MissionOrderVM), "UpdateOrderShortcuts");

        private static MissionOrderVM _activeOrderVM;
        private static OrderSetVM _delegateOrderSetVM;
        private static OrderSetVM _speedOrderSetVM;
        private static OrderSetVM _formationOrderSetVM;
        private static PlayerFormationVisualOrderSet _formationVisualOrderSet;
        private static bool _updatingShortcuts;

        public static bool IsOrderMenuOpenAndNotTransferring()
        {
            return _activeOrderVM != null &&
                   _activeOrderVM.IsToggleOrderShown &&
                   !(_activeOrderVM.TroopController?.IsTransferActive ?? false);
        }

        public static void RefreshCustomOrderStates()
        {
            _delegateOrderSetVM?.RefreshState();
            _speedOrderSetVM?.RefreshState();
            _formationOrderSetVM?.RefreshState();
            _formationOrderSetVM?.RefreshOrderStates();
        }

        public static bool ToggleFormationSubmenu()
        {
            if (_activeOrderVM == null || _formationOrderSetVM == null)
                return false;

            if (_activeOrderVM.IsToggleOrderShown && _activeOrderVM.SelectedOrderSet == _formationOrderSetVM)
            {
                _formationOrderSetVM.ExecuteDeSelect();
                _activeOrderVM.TryCloseToggleOrder(false);
                return true;
            }

            _formationVisualOrderSet?.RebuildOrders(Mission.Current?.PlayerTeam);
            _formationOrderSetVM.RefreshOrders();

            if (!_activeOrderVM.IsToggleOrderShown)
                _activeOrderVM.OpenToggleOrder(false, false);

            if (_activeOrderVM.SelectedOrderSet != null && _activeOrderVM.SelectedOrderSet != _formationOrderSetVM)
                _activeOrderVM.SelectedOrderSet.ExecuteDeSelect();

            _activeOrderVM.TrySelectOrderSet(_formationOrderSetVM);
            RefreshCustomOrderStates();
            return true;
        }

        private static void ApplyCustomShortcuts(MissionOrderVM vm)
        {
            if (vm == null)
                return;

            DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
            if (settings == null || !settings.EnableMod || !settings.ShowInOrderMenu)
                return;

            bool showFirstColumnShortcuts = vm.SelectedOrderSet == null;

            ApplyShortcut(_delegateOrderSetVM, settings.ToggleAIControlKey?.SelectedValue, "F10", showFirstColumnShortcuts, vm.CanUseShortcuts);
            ApplyShortcut(_speedOrderSetVM, settings.ToggleBattleSpeedKey?.SelectedValue, "F11", showFirstColumnShortcuts, vm.CanUseShortcuts);
            ApplyShortcut(_formationOrderSetVM, settings.FormationMenuKey?.SelectedValue, "F12", showFirstColumnShortcuts, vm.CanUseShortcuts);
        }

        private static void ApplyShortcut(
            OrderSetVM orderSetVM,
            string configuredKey,
            string fallbackKey,
            bool showShortcut,
            bool canUseShortcuts)
        {
            if (orderSetVM == null)
                return;

            if (!showShortcut)
            {
                orderSetVM.SetShortcutKey(null);
                orderSetVM.UpdateCanUseShortcuts(canUseShortcuts);
                return;
            }

            string keyText = string.IsNullOrWhiteSpace(configuredKey) ? fallbackKey : configuredKey.Trim();
            InputKeyItemVM keyItem = InputKeyItemVM.CreateFromForcedID(keyText, new TextObject(keyText), false);
            keyItem?.SetForcedVisibility(true);
            orderSetVM.SetShortcutKey(keyItem);
            orderSetVM.UpdateCanUseShortcuts(canUseShortcuts);
        }

        private static void ClearReferences()
        {
            _activeOrderVM = null;
            _delegateOrderSetVM = null;
            _speedOrderSetVM = null;
            _formationOrderSetVM = null;
            _formationVisualOrderSet = null;
        }

        [HarmonyPatch(typeof(VisualOrder), nameof(VisualOrder.GetActiveState))]
        private static class VisualOrderGetActiveStatePatch
        {
            private static void Postfix(VisualOrder __instance, ref OrderState __result)
            {
                if (__instance is ICustomStateVisualOrder custom)
                {
                    __result = custom.GetCustomActiveState();
                }
            }
        }

        [HarmonyPatch(typeof(OrderSetVM), "OnSelectedStateChanged")]
        private static class OrderSetVMOnSelectedStateChangedPatch
        {
            private static void Postfix(OrderSetVM __instance)
            {
                if (__instance == null)
                    return;

                __instance.OnPropertyChanged("IsSelectedTop");
                __instance.OnPropertyChanged("IsSelectedBottom");
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), "PopulateOrderSets")]
        private static class MissionOrderVMPopulateOrderSetsPatch
        {
            private static void Postfix(MissionOrderVM __instance)
            {
                ClearReferences();
                _activeOrderVM = __instance;

                if (__instance == null)
                    return;

                DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
                if (settings == null || !settings.EnableMod || !settings.ShowInOrderMenu)
                    return;

                if (DelegateYourCharacterMissionBehavior.Current == null)
                    return;

                OrderController orderController = __instance.OrderController;
                if (orderController == null)
                    return;

                _delegateOrderSetVM = new OrderSetVM(orderController, new DelegateCharacterVisualOrderSet());
                _speedOrderSetVM = new OrderSetVM(orderController, new BattleSpeedVisualOrderSet());

                _formationVisualOrderSet = new PlayerFormationVisualOrderSet();
                _formationVisualOrderSet.RebuildOrders(Mission.Current?.PlayerTeam);
                _formationOrderSetVM = new OrderSetVM(orderController, _formationVisualOrderSet);

                __instance.OrderSets.Add(_delegateOrderSetVM);
                __instance.OrderSets.Add(_speedOrderSetVM);
                __instance.OrderSets.Add(_formationOrderSetVM);
                __instance.HasAnyCascadingOrders = true;

                ApplyCustomShortcuts(__instance);
                RefreshCustomOrderStates();
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), "UpdateOrderShortcuts")]
        private static class MissionOrderVMUpdateOrderShortcutsPatch
        {
            private static void Postfix(MissionOrderVM __instance)
            {
                if (__instance == _activeOrderVM)
                {
                    ApplyCustomShortcuts(__instance);
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), "OnOrderSetSelectionStateChanged")]
        private static class MissionOrderVMOnOrderSetSelectionStateChangedPatch
        {
            private static void Postfix(MissionOrderVM __instance, OrderSetVM orderSet, bool isSelected)
            {
                if (_updatingShortcuts || __instance != _activeOrderVM || !isSelected || orderSet != _formationOrderSetVM)
                    return;

                if (_formationVisualOrderSet == null)
                    return;

                _updatingShortcuts = true;
                try
                {
                    _formationVisualOrderSet.RebuildOrders(Mission.Current?.PlayerTeam);
                    _formationOrderSetVM.RefreshOrders();
                    UpdateOrderShortcutsMethod?.Invoke(__instance, null);
                    RefreshCustomOrderStates();
                }
                finally
                {
                    _updatingShortcuts = false;
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), nameof(MissionOrderVM.OnFinalize))]
        private static class MissionOrderVMOnFinalizePatch
        {
            private static void Postfix(MissionOrderVM __instance)
            {
                if (__instance == _activeOrderVM)
                {
                    ClearReferences();
                }
            }
        }
    }
}
