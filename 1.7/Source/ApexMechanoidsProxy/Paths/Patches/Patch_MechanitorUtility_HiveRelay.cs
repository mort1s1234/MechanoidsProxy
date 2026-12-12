using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Paths.Patches
{
    [HarmonyPatch(typeof(MechanitorUtility), nameof(MechanitorUtility.InMechanitorCommandRange))]
    public static class Patch_MechanitorUtility_HiveRelay
    {
        public static void Postfix(Pawn mech, LocalTargetInfo target, ref bool __result)
        {
            if (!__result && HiveRelay.Covers(mech, target))
            {
                __result = true;
            }
        }
    }
}
