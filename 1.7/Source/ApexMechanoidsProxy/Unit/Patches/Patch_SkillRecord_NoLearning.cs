using HarmonyLib;
using RimWorld;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(SkillRecord), nameof(SkillRecord.Learn))]
    public static class Patch_SkillRecord_NoLearning
    {
        public static bool Prefix(SkillRecord __instance)
        {
            return !__instance.Pawn.IsProxy();
        }
    }
}
