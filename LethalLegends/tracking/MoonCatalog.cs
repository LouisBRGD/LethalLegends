namespace LethalLegends.Tracking
{
    internal static class MoonCatalog
    {
        private static readonly HashSet<string> FreeMoons =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "Experimentation",
                "Assurance",
                "Vow",
                "Offense",
                "March",
                "Adamance"
            };

        private static readonly HashSet<string> PaidMoons =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "Rend",
                "Dine",
                "Titan",
                "Artifice",
                "Embrion"
            };

        private static readonly HashSet<string> AllMoons =
            new(FreeMoons, StringComparer.OrdinalIgnoreCase);

        static MoonCatalog()
        {
            AllMoons.UnionWith(PaidMoons);
        }

        public static int TotalCount => AllMoons.Count;

        public static int FreeCount => FreeMoons.Count;

        public static int PaidCount => PaidMoons.Count;

        public static bool IsVanilla(string moon)
        {
            return AllMoons.Contains(moon);
        }

        public static bool IsFree(string moon)
        {
            return FreeMoons.Contains(moon);
        }

        public static bool IsPaid(string moon)
        {
            return PaidMoons.Contains(moon);
        }

        public static bool ContainsAll(
            HashSet<string> visitedMoons)
        {
            return visitedMoons.IsSupersetOf(AllMoons);
        }

        public static string Normalize(string? planetName)
        {
            if (string.IsNullOrWhiteSpace(planetName))
                return string.Empty;

            string name = planetName.Trim();

            int index = 0;

            while (index < name.Length && char.IsDigit(name[index]))
            {
                index++;
            }

            return name.Substring(index).Trim();
        }

        public static bool ContainsAllPaid(HashSet<string> visitedMoons)
        {
            return visitedMoons.IsSupersetOf(PaidMoons);
        }
    }
}