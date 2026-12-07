using System;
using TaleWorlds.MountAndBlade;

namespace DelegateYourCharacter.Logic
{
    public static class BattleSpeedController
    {
        public static bool IsActive { get; private set; }
        public static float CurrentMultiplier { get; private set; } = 1.0f;

        public static bool Toggle(Mission mission, float multiplier)
        {
            if (IsActive)
            {
                Disable(mission);
                return false;
            }

            Enable(mission, multiplier);
            return true;
        }

        public static void Enable(Mission mission, float multiplier)
        {
            CurrentMultiplier = ClampMultiplier(multiplier);
            IsActive = true;
            ApplyIfEligible(mission);
        }

        public static void Disable(Mission mission)
        {
            IsActive = false;
            CurrentMultiplier = 1.0f;

            if (mission?.Scene != null && !mission.IsFastForward && mission.Scene.TimeSpeed > 1.0f)
            {
                mission.Scene.TimeSpeed = 1.0f;
            }
        }

        public static void UpdateMultiplier(Mission mission, float multiplier)
        {
            if (!IsActive)
                return;

            CurrentMultiplier = ClampMultiplier(multiplier);
            ApplyIfEligible(mission);
        }

        public static void Reset(Mission mission)
        {
            Disable(mission);
        }

        private static void ApplyIfEligible(Mission mission)
        {
            if (mission?.Scene == null)
                return;

            if (MissionState.Current != null && MissionState.Current.Paused)
                return;

            if (mission.IsFastForward)
                return;

            // Preserve native slow-motion when tactical order menu is open
            if (mission.Scene.TimeSpeed < 0.99f)
                return;

            mission.Scene.TimeSpeed = CurrentMultiplier;
        }

        private static float ClampMultiplier(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                return 3.0f;

            return Math.Max(1.0f, Math.Min(10.0f, value));
        }
    }
}
