using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch]
    public static class Patch_RitualRoleAssignments_ProxySpectates
    {
        private static readonly MethodInfo RaceProps = AccessTools.PropertyGetter(typeof(Pawn), nameof(Pawn.RaceProps));

        private static readonly MethodInfo Humanlike = AccessTools.PropertyGetter(typeof(RaceProperties), nameof(RaceProperties.Humanlike));

        private static readonly MethodInfo CountsAsHumanlike = AccessTools.Method(typeof(ProxyUtility), nameof(ProxyUtility.CountsAsHumanlike));

        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(RitualRoleAssignments), nameof(RitualRoleAssignments.CanEverSpectate));
            yield return AccessTools.Method(typeof(RitualRoleAssignments), nameof(RitualRoleAssignments.PawnNotAssignableReason),
                new[] { typeof(Pawn), typeof(RitualRole), typeof(Precept_Ritual), typeof(RitualRoleAssignments), typeof(TargetInfo), typeof(bool).MakeByRefType() });
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            CodeMatcher matcher = new CodeMatcher(instructions)
                .MatchStartForward(new CodeMatch(OpCodes.Callvirt, RaceProps), new CodeMatch(OpCodes.Callvirt, Humanlike))
                .ThrowIfInvalid("APMP: humanlike check not found in " + original.Name)
                .SetInstruction(new CodeInstruction(OpCodes.Call, CountsAsHumanlike))
                .Advance(1)
                .RemoveInstruction();
            return matcher.InstructionEnumeration();
        }
    }
}
