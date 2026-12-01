using System.Collections;
using System.Collections.Generic;
using LethalLegends.Achievements;
using UnityEngine;

namespace LethalLegends.Tracking
{
    internal static class FunBoomboxTracker
    {
        private const float RequiredDuration = 300f;

        private static readonly Dictionary<BoomboxItem, Coroutine>
            ActiveBoomboxes = new();

        private static readonly WaitForSeconds MusicDuration =
            new(RequiredDuration);

        public static void RecordStart(BoomboxItem boombox)
        {
            if (!AchievementManager.IsUnlocked("fun_just_dance"))
                AchievementManager.Unlock("fun_just_dance");

            if (AchievementManager.IsUnlocked("fun_spotify") ||
                boombox == null ||
                StartOfRound.Instance == null)
                return;

            RecordStop(boombox);

            ActiveBoomboxes[boombox] =
                StartOfRound.Instance.StartCoroutine(
                    TrackMusic(boombox));
        }

        public static void RecordStop(BoomboxItem boombox)
        {
            if (!ActiveBoomboxes.TryGetValue(
                boombox, out var coroutine))
                return;

            ActiveBoomboxes.Remove(boombox);

            if (StartOfRound.Instance != null)
                StartOfRound.Instance.StopCoroutine(coroutine);
        }

        private static IEnumerator TrackMusic(BoomboxItem boombox)
        {
            yield return MusicDuration;

            ActiveBoomboxes.Remove(boombox);

            if (boombox == null ||
                !boombox.isPlayingMusic ||
                boombox.boomboxAudio == null ||
                !boombox.boomboxAudio.isPlaying)
                yield break;

            AchievementManager.Unlock("fun_spotify");

            Reset();
        }

        public static void Reset()
        {
            var round = StartOfRound.Instance;

            if (round != null)
            {
                foreach (var coroutine in ActiveBoomboxes.Values)
                {
                    round.StopCoroutine(coroutine);
                }
            }

            ActiveBoomboxes.Clear();
        }
    }
}