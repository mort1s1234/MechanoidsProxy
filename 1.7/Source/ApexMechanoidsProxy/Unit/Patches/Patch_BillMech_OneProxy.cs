using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(Bill_Mech), nameof(Bill_Mech.ShouldDoNow))]
    public static class Patch_BillMech_OneProxy
    {
        public static void Postfix(Bill_Mech __instance, ref bool __result)
        {
            if (!__result || __instance.recipe != APMP_DefOf.APMP_GestateProxy || __instance.State != FormingState.Gathering)
            {
                return;
            }
            if (ProxyLimit.Reached(__instance))
            {
                JobFailReason.Is("APMP_OnlyOneProxy".Translate());
                __result = false;
            }
        }
    }
}
