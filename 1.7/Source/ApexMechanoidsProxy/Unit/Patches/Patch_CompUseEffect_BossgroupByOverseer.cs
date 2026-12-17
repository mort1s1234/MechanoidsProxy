using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch]
    public static class Patch_CompUseEffect_BossgroupByOverseer
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (Type effect in ProxyUsables.MechanitorEffects)
            {
                yield return AccessTools.Method(effect, nameof(CompUseEffect.CanBeUsedBy), new[] { typeof(Pawn) });
            }
        }

        public static void Prefix([HarmonyArgument("p")] ref Pawn user)
        {
            if (user.IsProxy())
            {
                user = user.GetOverseer() ?? user;
            }
        }
    }
}
