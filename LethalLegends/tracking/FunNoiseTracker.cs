using LethalLegends.Achievements;

namespace LethalLegends.Tracking
{
    internal static class FunNoiseTracker
    {
        public static bool IsLocalNoiseActive { get; private set; }

        public static void BeginNoise()
        {
            IsLocalNoiseActive =
                !AchievementManager.IsUnlocked("fun_par_ici");
        }

        public static void EndNoise()
        {
            IsLocalNoiseActive = false;
        }

        public static void RecordDogReaction()
        {
            if (!IsLocalNoiseActive)
                return;

            IsLocalNoiseActive = false;

            AchievementManager.Unlock("fun_par_ici");
        }

        public static void RecordNoiseMakerUse()
        {
            long total = AchievementProgressManager.Increment(
                ProgressKeys.TotalNoiseMakerUses);

            if (total >= 1)
                AchievementManager.Unlock("fun_pouet_pouet");

            if (total >= 25)
                AchievementManager.Unlock("fun_signalisation");

            if (total >= 100)
                AchievementManager.Unlock("fun_insupportable");
        }
    }
}