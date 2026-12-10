using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Paths.Patches
{
    [HarmonyPatch(typeof(MechanitorUtility), nameof(MechanitorUtility.CanDraftMech))]
    public static class Patch_MechanitorUtility_HiveMalfunction
    {
        public static void Postfix(Pawn mech, ref AcceptanceReport __result)
        {
            if (!__result.Accepted || !mech.health.hediffSet.HasHediff(APMP_DefOf.APMP_HiveMalfunction))
            {
                return;
            }
            __result = "APMP_HiveMalfunctionNoDraft".Translate(mech.Named("PAWN"));
        }
    }
}
