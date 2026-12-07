using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(ITab_Pawn_Gear), "CanControlColonist", MethodType.Getter)]
    public static class Patch_ITabPawnGear_ProxyDrop
    {
        private static readonly Func<ITab_Pawn_Gear, Pawn> SelPawnForGear =
            AccessTools.MethodDelegate<Func<ITab_Pawn_Gear, Pawn>>(AccessTools.PropertyGetter(typeof(ITab_Pawn_Gear), "SelPawnForGear"));

        private static readonly Func<ITab_Pawn_Gear, bool> CanControl =
            AccessTools.MethodDelegate<Func<ITab_Pawn_Gear, bool>>(AccessTools.PropertyGetter(typeof(ITab_Pawn_Gear), "CanControl"));

        public static void Postfix(ITab_Pawn_Gear __instance, ref bool __result)
        {
            if (__result)
            {
                return;
            }
            Pawn pawn = SelPawnForGear(__instance);
            __result = pawn.IsProxy() && pawn.IsColonyMechPlayerControlled && CanControl(__instance);
        }
    }
}
