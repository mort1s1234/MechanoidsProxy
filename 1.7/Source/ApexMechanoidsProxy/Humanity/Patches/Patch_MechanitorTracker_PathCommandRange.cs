using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Humanity.Patches
{
    [HarmonyPatch(typeof(Pawn_MechanitorTracker), nameof(Pawn_MechanitorTracker.CanCommandTo))]
    public static class Patch_MechanitorTracker_PathCommandRange
    {
        public static void Postfix(Pawn_MechanitorTracker __instance, LocalTargetInfo target, ref bool __result)
        {
            if (__result || !target.Cell.InBounds(__instance.Pawn.MapHeld))
            {
                return;
            }
            float range = ProxyPathUtility.CommandRangeOf(__instance.Pawn);
            if (range > ProxyPathUtility.VanillaCommandRange)
            {
                __result = __instance.Pawn.Position.InHorDistOf(target.Cell, range);
            }
        }
    }
}
