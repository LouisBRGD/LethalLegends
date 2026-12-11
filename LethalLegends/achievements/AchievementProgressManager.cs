
using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using LethalLegends.Persistence;

namespace LethalLegends.Achievements
{
    public static class AchievementProgressManager
    {
        private static readonly Dictionary<string, ConfigEntry<long>>
            Counters = new();

        private static readonly Dictionary<string, ConfigEntry<string>>
            Values = new();

        // ============================================================
        // SHARED HELPERS
        // ============================================================

        private static ConfigEntry<long> GetCounterEntry(string key)
        {
            if (Values.ContainsKey(key))
                throw new InvalidOperationException(
                    $"Progress key already registered as string: {key}"
                );

            if (!Counters.TryGetValue(key, out var entry))
            {
                entry = AchievementStorage.BindProgress(key, 0L);
                Counters.Add(key, entry);
            }

            return entry;
        }

        private static ConfigEntry<string> GetValueEntry(string key)
        {
            if (Counters.ContainsKey(key))
                throw new InvalidOperationException(
                    $"Progress key already registered as counter: {key}"
                );

            if (!Values.TryGetValue(key, out var entry))
            {
                entry = AchievementStorage.BindProgress(key, "");
                Values.Add(key, entry);
            }

            return entry;
        }

        // ============================================================
        // PERSISTENT COUNTERS
        // ============================================================

        public static long GetCounter(string key)
        {
            return GetCounterEntry(key).Value;
        }

        public static void SetCounter(string key, long value)
        {
            var entry = GetCounterEntry(key);

            value = Math.Max(0L, value);

            if (entry.Value == value)
                return;

            entry.Value = value;

            AchievementStorage.SaveProgress();
        }

        public static long Increment(string key, long amount = 1)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            long current = GetCounter(key);

            long next = current > long.MaxValue - amount
                ? long.MaxValue
                : current + amount;

            SetCounter(key, next);

            return next;
        }

        public static void ResetCounter(string key)
        {
            SetCounter(key, 0);
        }

        // ============================================================
        // PERSONAL RECORDS
        // ============================================================

        public static long UpdateRecord(string key, long candidate)
        {
            long current = GetCounter(key);

            if (candidate > current)
            {
                SetCounter(key, candidate);
                return candidate;
            }

            return current;
        }

        // ============================================================
        // PERSISTENT STRING VALUES
        // ============================================================

        public static string GetValue(string key)
        {
            return GetValueEntry(key).Value;
        }

        public static void SetValue(string key, string value)
        {
            var entry = GetValueEntry(key);

            if (entry.Value == value)
                return;

            entry.Value = value;

            AchievementStorage.SaveProgress();
        }

        // ============================================================
        // PERSISTENT COLLECTIONS
        // ============================================================

        public static HashSet<string> GetCollection(string key)
        {
            return new HashSet<string>(
                GetValue(key).Split(
                    new[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries
                ),
                StringComparer.Ordinal
            );
        }

        public static bool AddToCollection(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Contains(","))
                throw new ArgumentException(
                    "Invalid collection value.",
                    nameof(value)
                );

            HashSet<string> collection = GetCollection(key);

            if (!collection.Add(value))
                return false;

            SetValue(key, string.Join(",", collection));

            return true;
        }

        public static int GetCollectionCount(string key)
        {
            return GetCollection(key).Count;
        }

        // ============================================================
        // PROGRESSION RESET
        // ============================================================

        public static void ResetProgress()
        {
            foreach (var entry in Counters.Values)
            {
                entry.Value = 0L;
            }

            foreach (var entry in Values.Values)
            {
                entry.Value = string.Empty;
            }

            AchievementStorage.SaveProgress();
        }
    }
}
