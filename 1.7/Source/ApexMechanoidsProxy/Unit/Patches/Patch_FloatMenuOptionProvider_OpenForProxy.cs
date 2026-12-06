using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(FloatMenuOptionProvider), nameof(FloatMenuOptionProvider.SelectedPawnValid))]
    public static class Patch_FloatMenuOptionProvider_OpenForProxy
    {
        private static readonly HashSet<Type> OpenProviders = new HashSet<Type>
        {
            typeof(FloatMenuOptionProvider_Equip)
        };

        public static void Postfix(FloatMenuOptionProvider __instance, Pawn pawn, ref bool __result)
        {
            if (__result || !OpenProviders.Contains(__instance.GetType()))
            {
                return;
            }
            __result = pawn.IsProxy();
        }
    }
}
