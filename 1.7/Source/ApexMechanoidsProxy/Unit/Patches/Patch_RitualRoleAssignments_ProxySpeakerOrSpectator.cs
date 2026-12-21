using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(RitualRoleAssignments), nameof(RitualRoleAssignments.PawnNotAssignableReason),
        new[] { typeof(Pawn), typeof(RitualRole), typeof(Precept_Ritual), typeof(RitualRoleAssignments), typeof(TargetInfo), typeof(bool) },
        new[] { ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Out })]
    public static class Patch_RitualRoleAssignments_ProxySpeakerOrSpectator
    {
        public static bool Prefix([HarmonyArgument("p")] Pawn candidate, RitualRole role, ref bool stillAddToPawnList, ref string __result)
        {
            if (role == null || role is RitualRoleTag || !candidate.IsProxy())
            {
                return true;
            }
            stillAddToPawnList = false;
            __result = "APMP_RitualProxyOnlySpeakerOrSpectator".Translate(candidate.Named("PAWN")).Resolve();
            return false;
        }
    }
}
