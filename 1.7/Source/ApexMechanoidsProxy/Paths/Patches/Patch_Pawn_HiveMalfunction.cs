using HarmonyLib;
using Verse;

namespace ApexMechanoidsProxy.Paths.Patches
{
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.IsColonyMechPlayerControlled), MethodType.Getter)]
    public static class Patch_Pawn_HiveMalfunction
    {
        public static void Postfix(Pawn __instance, ref bool __result)
        {
            if (__result && __instance.health.hediffSet.HasHediff(APMP_DefOf.APMP_HiveMalfunction))
            {
                __result = false;
            }
        }
    }
}
