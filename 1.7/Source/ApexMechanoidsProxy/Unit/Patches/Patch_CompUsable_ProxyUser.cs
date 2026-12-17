using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(CompUsable), nameof(CompUsable.CanBeUsedBy))]
    public static class Patch_CompUsable_ProxyUser
    {
        private static readonly MethodInfo RaceProps = AccessTools.PropertyGetter(typeof(Pawn), nameof(Pawn.RaceProps));

        private static readonly MethodInfo IsFlesh = AccessTools.PropertyGetter(typeof(RaceProperties), nameof(RaceProperties.IsFlesh));

        private static readonly MethodInfo CountsAsFleshUser = AccessTools.Method(typeof(ProxyUsables), nameof(ProxyUsables.CountsAsFleshUser));

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            CodeMatcher matcher = new CodeMatcher(instructions)
                .MatchStartForward(new CodeMatch(OpCodes.Callvirt, RaceProps), new CodeMatch(OpCodes.Callvirt, IsFlesh))
                .ThrowIfInvalid("APMP: flesh check not found in CompUsable.CanBeUsedBy")
                .SetInstruction(new CodeInstruction(OpCodes.Ldarg_0))
                .Advance(1)
                .SetInstruction(new CodeInstruction(OpCodes.Call, CountsAsFleshUser));
            return matcher.InstructionEnumeration();
        }
    }
}
