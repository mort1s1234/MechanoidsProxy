using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink.Patches
{
    [HarmonyPatch(typeof(MechWorkUtility), nameof(MechWorkUtility.SpecialDisplayStats))]
    public static class Patch_MechWorkUtility_ProxySkillLine
    {
        private const int SkillLinePriority = 501;

        public static void Postfix(ThingDef parentDef, ref IEnumerable<StatDrawEntry> __result)
        {
            if (parentDef == APMP_DefOf.APMP_Mech_Proxy)
            {
                __result = ReplaceSkillLine(__result);
            }
        }

        private static IEnumerable<StatDrawEntry> ReplaceSkillLine(IEnumerable<StatDrawEntry> entries)
        {
            foreach (StatDrawEntry entry in entries)
            {
                if (entry.category == StatCategoryDefOf.PawnWork && entry.DisplayPriorityWithinCategory == SkillLinePriority)
                {
                    yield return new StatDrawEntry(StatCategoryDefOf.PawnWork, "MechWorkSkill".Translate(),
                        "APMP_MechWorkSkillCopied".Translate(), "APMP_MechWorkSkillCopiedDesc".Translate(), SkillLinePriority);
                    continue;
                }
                yield return entry;
            }
        }
    }
}
