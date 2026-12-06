using System.Collections.Generic;
using System.Reflection;
using ApexMechanoidsProxy.Unit;
using HarmonyLib;
using RimWorld;

namespace ApexMechanoidsProxy.NeuralLink.Patches
{
    [HarmonyPatch]
    public static class Patch_SkillRecord_CopyMasterLevel
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(SkillRecord), nameof(SkillRecord.GetLevel));
            yield return AccessTools.Method(typeof(SkillRecord), nameof(SkillRecord.GetLevelForUI));
        }

        public static void Postfix(SkillRecord __instance, bool includeAptitudes, ref int __result)
        {
            if (!__instance.Pawn.IsProxy() || __instance.TotallyDisabled)
            {
                return;
            }
            __result = NeuralLinkUtility.CopiedLevel(__instance, includeAptitudes);
        }
    }
}
