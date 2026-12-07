using System;
using TaleWorlds.InputSystem;

namespace DelegateYourCharacter.Logic
{
    public static class KeyBindingHelper
    {
        private static readonly string[] SupportedKeys =
        {
            "F6", "F7", "F8", "F9", "F10", "F11", "F12",
            "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
            "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
            "Home", "End", "Insert", "Delete",
            "Minus", "Equals", "Comma", "Period", "Slash", "Tilde", "Tab"
        };

        public static string[] GetKeyList() => (string[])SupportedKeys.Clone();

        public static int GetDefaultIndex(string keyName)
        {
            int idx = Array.FindIndex(SupportedKeys, k => string.Equals(k, keyName, StringComparison.OrdinalIgnoreCase));
            return idx >= 0 ? idx : 0;
        }

        public static bool TryParseKey(string keyName, out InputKey key)
        {
            key = InputKey.Invalid;
            if (string.IsNullOrWhiteSpace(keyName))
                return false;

            return Enum.TryParse(keyName.Trim(), true, out key) && key != InputKey.Invalid;
        }
    }
}
