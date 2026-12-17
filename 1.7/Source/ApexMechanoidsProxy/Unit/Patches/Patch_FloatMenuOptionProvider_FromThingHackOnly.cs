using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(FloatMenuOptionProvider), nameof(FloatMenuOptionProvider.TargetThingValid))]
    public static class Patch_FloatMenuOptionProvider_FromThingHackOnly
    {
        public static void Postfix(FloatMenuOptionProvider __instance, Thing thing, FloatMenuContext context, ref bool __result)
        {
            if (!__result || !(__instance is FloatMenuOptionProvider_FromThing) || !context.FirstSelectedPawn.IsProxy())
            {
                return;
            }
            __result = thing.TryGetComp<CompHackable>() != null || ProxyUsables.OffersMechanitorEffect(thing);
        }
    }
}
