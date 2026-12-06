using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(ITab_Pawn_Social), nameof(ITab_Pawn_Social.IsVisible), MethodType.Getter)]
    public static class Patch_ITabPawnSocial_ShowForProxy
    {
        private static readonly Func<ITab_Pawn_Social, Pawn> SocialPawn =
            AccessTools.MethodDelegate<Func<ITab_Pawn_Social, Pawn>>(
                AccessTools.PropertyGetter(typeof(ITab_Pawn_Social), "SelPawnForSocialInfo"));

        public static void Postfix(ITab_Pawn_Social __instance, ref bool __result)
        {
            if (__result)
            {
                return;
            }
            Pawn pawn = SocialPawn(__instance);
            __result = pawn.IsProxy() && pawn.relations != null;
        }
    }
}
