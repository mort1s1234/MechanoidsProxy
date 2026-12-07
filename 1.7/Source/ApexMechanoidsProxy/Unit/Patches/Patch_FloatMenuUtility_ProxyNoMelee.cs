using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(FloatMenuUtility), nameof(FloatMenuUtility.GetMeleeAttackAction))]
    public static class Patch_FloatMenuUtility_ProxyNoMelee
    {
        public static void Postfix(Pawn pawn, ref Action __result, ref string failStr)
        {
            if (__result != null && pawn.IsProxy())
            {
                __result = null;
                failStr = "APMP_ProxyNoMelee".Translate();
            }
        }
    }
}
