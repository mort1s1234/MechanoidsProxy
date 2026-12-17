using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(FloatMenuOptionProvider_WorkGivers), "GetWorkGiverOption")]
    public static class Patch_FloatMenuOptionProviderWorkGivers_ProxyHackOnly
    {
        public static bool Prefix(Pawn pawn, WorkGiverDef workGiver, ref FloatMenuOption __result)
        {
            if (!pawn.IsProxy() || workGiver.Worker is WorkGiver_Hack)
            {
                return true;
            }
            __result = null;
            return false;
        }
    }
}
