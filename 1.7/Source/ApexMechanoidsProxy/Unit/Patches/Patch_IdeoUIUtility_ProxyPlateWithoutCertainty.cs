using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(IdeoUIUtility), nameof(IdeoUIUtility.DrawIdeoPlate))]
    public static class Patch_IdeoUIUtility_ProxyPlateWithoutCertainty
    {
        public static void Prefix(ref Pawn pawn)
        {
            if (pawn != null && pawn.ideo == null)
            {
                pawn = null;
            }
        }
    }
}
