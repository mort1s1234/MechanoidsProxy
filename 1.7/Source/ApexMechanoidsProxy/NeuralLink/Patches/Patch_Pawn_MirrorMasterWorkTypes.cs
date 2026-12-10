using System.Collections.Generic;
using ApexMechanoidsProxy.Unit;
using HarmonyLib;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink.Patches
{
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.GetDisabledWorkTypes))]
    public static class Patch_Pawn_MirrorMasterWorkTypes
    {
        public static void Postfix(Pawn __instance, bool permanentOnly, List<WorkTypeDef> __result)
        {
            if (!__instance.IsProxy())
            {
                return;
            }
            __instance.GetComp<CompProxy>()?.MergeMasterDisabledWorkTypes(__result, permanentOnly);
        }
    }
}
