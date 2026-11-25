
using System;
using System.Reflection;
using HarmonyLib;

namespace LethalLegends.Patches
{
    public static class SafePatchLoader
    {
        public static void ApplyAll(Harmony harmony)
        {
            int loaded = 0;
            int failed = 0;

            LethalLegendsPlugin.Log.LogInfo(
                "[Harmony] Starting safe patch loading..."
            );

            Assembly assembly = typeof(SafePatchLoader).Assembly;

            foreach (Type type in AccessTools.GetTypesFromAssembly(assembly))
            {
                try
                {
                    if (!type.IsDefined(typeof(HarmonyPatch), false))
                        continue;

                    var processor = harmony.CreateClassProcessor(type);

                    processor.Patch();

                    loaded++;

                    LethalLegendsPlugin.Log.LogInfo(
                        $"[Harmony] OK: {type.FullName}"
                    );
                }
                catch (Exception exception)
                {
                    failed++;

                    LethalLegendsPlugin.Log.LogError(
                        $"[Harmony] FAILED: {type.FullName}"
                    );

                    LethalLegendsPlugin.Log.LogError(exception);
                }
            }

            LethalLegendsPlugin.Log.LogInfo(
                $"[Harmony] Patch loading completed: " +
                $"{loaded} loaded, {failed} failed."
            );

            if (failed > 0)
            {
                LethalLegendsPlugin.Log.LogWarning(
                    "[Harmony] Some patches failed. " +
                    "Lethal Legends may have limited functionality."
                );
            }
        }
    }
}
