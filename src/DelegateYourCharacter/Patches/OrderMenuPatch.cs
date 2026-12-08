using System;
using DelegateYourCharacter.Behaviors;
using DelegateYourCharacter.OrderUI;
using DelegateYourCharacter.Settings;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;

namespace DelegateYourCharacter.Patches
{
    internal static class OrderMenuPatch
    {
        private static MissionOrderVM _activeOrderVM;
        private static OrderSetVM _delegateOrderSetVM;
        private static OrderSetVM _speedOrderSetVM;
        private static BattleSpeedVisualOrderSet _speedVisualOrderSet;
        private static OrderSetVM _formationOrderSetVM;
        private static PlayerFormationVisualOrderSet _formationVisualOrderSet;

        public static bool IsOrderMenuOpenAndNotTransferring()
        {
            return _activeOrderVM != null &&
                   _activeOrderVM.IsToggleOrderShown &&
                   !(_activeOrderVM.TroopController?.IsTransferActive ?? false);
        }

        public static void RefreshCustomOrderStates()
        {
            try
            {
                _delegateOrderSetVM?.RefreshOrderStates();
                _formationOrderSetVM?.RefreshOrderStates();
                _speedOrderSetVM?.RefreshOrderStates();
            }
            catch (Exception ex)
            {
                Debug.Print($"[DelegateYourCharacter] Error in RefreshCustomOrderStates: {ex}", 0, Debug.DebugColor.Red);
            }
        }

        public static bool ToggleFormationSubmenu()
        {
            try
            {
                DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
                if (_activeOrderVM == null || settings == null || !settings.ShowInOrderMenu)
                    return false;

                if (_activeOrderVM.IsToggleOrderShown &&
                    _formationOrderSetVM != null &&
                    _activeOrderVM.SelectedOrderSet == _formationOrderSetVM)
                {
                    _formationOrderSetVM.ExecuteDeSelect();
                    _activeOrderVM.TryCloseToggleOrder(false);
                    return true;
                }

                if (!_activeOrderVM.IsToggleOrderShown)
                {
                    _activeOrderVM.OpenToggleOrder(false, false);
                    if (!_activeOrderVM.IsToggleOrderShown)
                        return false;
                }

                if (_formationOrderSetVM == null)
                    return false;

                if (_activeOrderVM.SelectedOrderSet != null && _activeOrderVM.SelectedOrderSet != _formationOrderSetVM)
                    _activeOrderVM.SelectedOrderSet.ExecuteDeSelect();

                _activeOrderVM.TrySelectOrderSet(_formationOrderSetVM);
                RefreshCustomOrderStates();
                return true;
            }
            catch (Exception ex)
            {
                Debug.Print($"[DelegateYourCharacter] Error in ToggleFormationSubmenu: {ex}", 0, Debug.DebugColor.Red);
                return false;
            }
        }

        public static bool ToggleSpeedSubmenu()
        {
            try
            {
                DelegateYourCharacterSettings settings = DelegateYourCharacterSettings.Instance;
                if (_activeOrderVM == null || settings == null || !settings.ShowInOrderMenu)
                    return false;

                if (_activeOrderVM.IsToggleOrderShown &&
                    _speedOrderSetVM != null &&
                    _activeOrderVM.SelectedOrderSet == _speedOrderSetVM)
                {
                    _speedOrderSetVM.ExecuteDeSelect();
                    _activeOrderVM.TryCloseToggleOrder(false);
                    return true;
                }

                if (!_activeOrderVM.IsToggleOrderShown)
                {
                    _activeOrderVM.OpenToggleOrder(false, false);
                    if (!_activeOrderVM.IsToggleOrderShown)
                        return false;
                }

                if (_speedOrderSetVM == null)
                    return false;

                if (_activeOrderVM.SelectedOrderSet != null && _activeOrderVM.SelectedOrderSet != _speedOrderSetVM)
                    _activeOrderVM.SelectedOrderSet.ExecuteDeSelect();

                _activeOrderVM.TrySelectOrderSet(_speedOrderSetVM);
                RefreshCustomOrderStates();
                return true;
            }
            catch (Exception ex)
            {
                Debug.Print($"[DelegateYourCharacter] Error in ToggleSpeedSubmenu: {ex}", 0, Debug.DebugColor.Red);
                return false;
            }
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
            ApplyShortcut(_formationOrderSetVM, settings.FormationMenuKey?.SelectedValue, "F11", showFirstColumnShortcuts, vm.CanUseShortcuts);
            ApplyShortcut(_speedOrderSetVM, settings.ToggleBattleSpeedKey?.SelectedValue, "F12", showFirstColumnShortcuts, vm.CanUseShortcuts);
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

            string keyText = string.IsNullOrWhiteSpace(configuredKey) ? fallbackKey : configuredKey.Trim();

            if (!showShortcut)
            {
                if (orderSetVM.ShortcutKey != null)
                {
                    orderSetVM.ShortcutKey.SetForcedVisibility(false);
                }
                else
                {
                    InputKeyItemVM hiddenKey = InputKeyItemVM.CreateFromForcedID(keyText, new TextObject(keyText), false);
                    hiddenKey?.SetForcedVisibility(false);
                    orderSetVM.SetShortcutKey(hiddenKey);
                }

                orderSetVM.UpdateCanUseShortcuts(canUseShortcuts);
                return;
            }

            InputKeyItemVM keyItem = InputKeyItemVM.CreateFromForcedID(keyText, new TextObject(keyText), false);
            keyItem?.SetForcedVisibility(true);
            orderSetVM.SetShortcutKey(keyItem);
            orderSetVM.UpdateCanUseShortcuts(canUseShortcuts);
        }

        private static void ClearCustomOrderSets()
        {
            _delegateOrderSetVM = null;
            _speedOrderSetVM = null;
            _speedVisualOrderSet = null;
            _formationOrderSetVM = null;
            _formationVisualOrderSet = null;
        }

        private static void ClearReferences()
        {
            _activeOrderVM = null;
            ClearCustomOrderSets();
        }

        [HarmonyPatch(typeof(VisualOrder), nameof(VisualOrder.GetActiveState))]
        private static class VisualOrderGetActiveStatePatch
        {
            private static void Postfix(VisualOrder __instance, ref OrderState __result)
            {
                try
                {
                    if (__instance is ICustomStateVisualOrder custom)
                    {
                        __result = custom.GetCustomActiveState();
                    }
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in VisualOrderGetActiveStatePatch: {ex}", 0, Debug.DebugColor.Red);
                }
            }
        }

        [HarmonyPatch(typeof(OrderSetVM), "OnSelectedStateChanged")]
        private static class OrderSetVMOnSelectedStateChangedPatch
        {
            private static void Postfix(OrderSetVM __instance)
            {
                try
                {
                    if (__instance == null)
                        return;

                    bool isBottom = OrderSetVMMixin.UsesBottomSubmenu(__instance);
                    __instance.OnPropertyChangedWithValue(__instance.IsSelected && !isBottom, "IsSelectedTop");
                    __instance.OnPropertyChangedWithValue(__instance.IsSelected && isBottom, "IsSelectedBottom");
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in OrderSetVMOnSelectedStateChangedPatch: {ex}", 0, Debug.DebugColor.Red);
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), MethodType.Constructor, new[] { typeof(OrderController), typeof(bool), typeof(bool) })]
        private static class MissionOrderVMConstructorPatch
        {
            private static void Postfix(MissionOrderVM __instance)
            {
                try
                {
                    if (__instance != null)
                    {
                        _activeOrderVM = __instance;
                    }
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in MissionOrderVMConstructorPatch: {ex}", 0, Debug.DebugColor.Red);
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), "DisplayOrderMessage")]
        private static class MissionOrderVMDisplayOrderMessagePatch
        {
            private static bool Prefix(OrderItemVM orderItem)
            {
                try
                {
                    return !(orderItem?.Order is ICustomStateVisualOrder);
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in MissionOrderVMDisplayOrderMessagePatch: {ex}", 0, Debug.DebugColor.Red);
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), "CheckCanBeOpened")]
        private static class MissionOrderVMCheckCanBeOpenedPatch
        {
            private static bool Prefix(MissionOrderVM __instance, bool displayMessage, ref bool __result)
            {
                try
                {
                    if (DelegateYourCharacterMissionBehavior.Current?.IsPlayerDelegated != true ||
                        Agent.Main == null ||
                        !Agent.Main.IsActive())
                    {
                        return true;
                    }

                    Team team = __instance?.Team;
                    if (team == null ||
                        !team.HasBots ||
                        !__instance.PlayerHasAnyTroopUnderThem ||
                        (!team.IsPlayerGeneral && !team.IsPlayerSergeant))
                    {
                        if (displayMessage)
                        {
                            InformationManager.DisplayMessage(new InformationMessage(
                                new TextObject("{=DQvGNQ0g}There isn't any unit under command.").ToString()));
                        }

                        __result = false;
                        return false;
                    }

                    Mission mission = Mission.Current;
                    if (mission != null && mission.IsMissionEnding)
                    {
                        __result = mission.CheckIfBattleInRetreat();
                        return false;
                    }

                    __result = true;
                    return false;
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in MissionOrderVMCheckCanBeOpenedPatch: {ex}", 0, Debug.DebugColor.Red);
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), "PopulateOrderSets")]
        private static class MissionOrderVMPopulateOrderSetsPatch
        {
            private static void Prefix()
            {
                try
                {
                    ClearCustomOrderSets();
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in MissionOrderVMPopulateOrderSetsPatch.Prefix: {ex}", 0, Debug.DebugColor.Red);
                }
            }

            private static void Postfix(MissionOrderVM __instance)
            {
                try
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

                    _speedVisualOrderSet = new BattleSpeedVisualOrderSet();
                    _speedVisualOrderSet.RebuildOrders(settings.BattleSpeedMultiplier);
                    _speedOrderSetVM = new OrderSetVM(orderController, _speedVisualOrderSet);

                    _formationVisualOrderSet = new PlayerFormationVisualOrderSet();
                    _formationVisualOrderSet.RebuildOrders(Mission.Current?.PlayerTeam);
                    _formationOrderSetVM = new OrderSetVM(orderController, _formationVisualOrderSet);

                    __instance.OrderSets.Add(_delegateOrderSetVM);
                    __instance.OrderSets.Add(_formationOrderSetVM);
                    __instance.OrderSets.Add(_speedOrderSetVM);
                    __instance.HasAnyCascadingOrders = true;

                    ApplyCustomShortcuts(__instance);
                    RefreshCustomOrderStates();
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in MissionOrderVMPopulateOrderSetsPatch.Postfix: {ex}", 0, Debug.DebugColor.Red);
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), "UpdateOrderShortcuts")]
        private static class MissionOrderVMUpdateOrderShortcutsPatch
        {
            private static void Postfix(MissionOrderVM __instance)
            {
                try
                {
                    if (__instance == null)
                        return;

                    if (_activeOrderVM == null)
                        _activeOrderVM = __instance;

                    if (__instance == _activeOrderVM)
                    {
                        ApplyCustomShortcuts(__instance);
                    }
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in MissionOrderVMUpdateOrderShortcutsPatch: {ex}", 0, Debug.DebugColor.Red);
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), "OnOrderSetSelectionStateChanged")]
        private static class MissionOrderVMOnOrderSetSelectionStateChangedPatch
        {
            private static void Postfix(MissionOrderVM __instance, OrderSetVM orderSet, bool isSelected)
            {
                try
                {
                    if (__instance != _activeOrderVM ||
                        !isSelected ||
                        (orderSet != _formationOrderSetVM && orderSet != _speedOrderSetVM))
                        return;

                    RefreshCustomOrderStates();
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in MissionOrderVMOnOrderSetSelectionStateChangedPatch: {ex}", 0, Debug.DebugColor.Red);
                }
            }
        }

        [HarmonyPatch(typeof(MissionOrderVM), nameof(MissionOrderVM.OnFinalize))]
        private static class MissionOrderVMOnFinalizePatch
        {
            private static void Postfix(MissionOrderVM __instance)
            {
                try
                {
                    if (__instance == _activeOrderVM)
                    {
                        ClearReferences();
                    }
                }
                catch (Exception ex)
                {
                    Debug.Print($"[DelegateYourCharacter] Error in MissionOrderVMOnFinalizePatch: {ex}", 0, Debug.DebugColor.Red);
                }
            }
        }
    }
}
