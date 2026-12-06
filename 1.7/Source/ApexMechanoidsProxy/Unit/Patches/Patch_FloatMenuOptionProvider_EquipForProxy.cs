using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(FloatMenuOptionProvider), nameof(FloatMenuOptionProvider.SelectedPawnValid))]
    public static class Patch_FloatMenuOptionProvider_EquipForProxy
    {
        public static void Postfix(FloatMenuOptionProvider __instance, Pawn pawn, ref bool __result)
        {
            if (__result || !(__instance is FloatMenuOptionProvider_Equip))
            {
                return;
            }
            __result = pawn.IsProxy();
        }
    }
}
