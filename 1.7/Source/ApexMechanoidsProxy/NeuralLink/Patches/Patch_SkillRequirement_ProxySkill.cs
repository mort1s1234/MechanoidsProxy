using ApexMechanoidsProxy.Unit;
using HarmonyLib;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink.Patches
{
    [HarmonyPatch(typeof(SkillRequirement), nameof(SkillRequirement.PawnSatisfies))]
    public static class Patch_SkillRequirement_ProxySkill
    {
        public static bool Prefix(SkillRequirement __instance, Pawn pawn, ref bool __result)
        {
            if (!pawn.IsProxy() || pawn.skills == null)
            {
                return true;
            }
            __result = pawn.skills.GetSkill(__instance.skill).Level >= __instance.minLevel;
            return false;
        }
    }
}
