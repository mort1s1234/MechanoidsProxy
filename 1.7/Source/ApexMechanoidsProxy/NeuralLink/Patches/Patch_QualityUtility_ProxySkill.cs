using ApexMechanoidsProxy.Unit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink.Patches
{
    [HarmonyPatch(typeof(QualityUtility), nameof(QualityUtility.GenerateQualityCreatedByPawn),
        new[] { typeof(Pawn), typeof(SkillDef), typeof(bool) })]
    public static class Patch_QualityUtility_ProxySkill
    {
        private static bool inside;

        public static bool Prefix(Pawn pawn, SkillDef relevantSkill, ref QualityCategory __result)
        {
            if (inside || !pawn.IsProxy() || pawn.skills == null)
            {
                return true;
            }
            inside = true;
            try
            {
                __result = QualityUtility.GenerateQualityCreatedByPawn(pawn.skills.GetSkill(relevantSkill).Level, false);
            }
            finally
            {
                inside = false;
            }
            return false;
        }
    }
}
