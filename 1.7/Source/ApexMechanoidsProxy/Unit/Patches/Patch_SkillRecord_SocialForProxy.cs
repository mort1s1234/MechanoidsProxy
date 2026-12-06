using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch]
    public static class Patch_SkillRecord_SocialForProxy
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.PropertyGetter(typeof(SkillRecord), nameof(SkillRecord.TotallyDisabled));
            yield return AccessTools.PropertyGetter(typeof(SkillRecord), nameof(SkillRecord.PermanentlyDisabled));
        }

        public static void Postfix(SkillRecord __instance, ref bool __result)
        {
            if (__result && __instance.def == SkillDefOf.Social && __instance.Pawn.IsProxy())
            {
                __result = false;
            }
        }
    }
}
