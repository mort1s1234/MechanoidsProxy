using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch]
    public static class Patch_PawnIdeo_ProxyTakesMasterIdeo
    {
        private static readonly MethodInfo PawnIdeo = AccessTools.PropertyGetter(typeof(Pawn), nameof(Pawn.Ideo));

        private static readonly MethodInfo IdeoOf = AccessTools.Method(typeof(ProxyUtility), nameof(ProxyUtility.IdeoOf));

        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(RitualRoleAssignments), nameof(RitualRoleAssignments.CanEverSpectate));
            yield return AccessTools.Method(typeof(RitualRoleAssignments), nameof(RitualRoleAssignments.PawnNotAssignableReason),
                new[] { typeof(Pawn), typeof(RitualRole), typeof(Precept_Ritual), typeof(RitualRoleAssignments), typeof(TargetInfo), typeof(bool).MakeByRefType() });
            yield return AccessTools.Method(typeof(RitualRoleTag), nameof(RitualRoleTag.AppliesToRole));
            yield return AccessTools.Method(typeof(PawnPortraitIconsDrawer), "CalculatePawnPortraitIcons");
            yield return AccessTools.Method(typeof(CharacterCardUtility), "DoTopStack");
            foreach (MethodBase closure in ClosuresOf(typeof(Precept_Ritual), nameof(Precept_Ritual.GetRitualBeginWindow)))
            {
                yield return closure;
            }
            foreach (MethodBase closure in ClosuresOf(typeof(CharacterCardUtility), "DoTopStack"))
            {
                yield return closure;
            }
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            int replaced = 0;
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.Calls(PawnIdeo))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = IdeoOf;
                    replaced++;
                }
                yield return instruction;
            }
            if (replaced == 0 && !original.DeclaringType.IsDefined(typeof(CompilerGeneratedAttribute), false))
            {
                throw new InvalidOperationException("APMP: no Pawn.Ideo read found in " + original.DeclaringType.Name + "." + original.Name);
            }
        }

        private static IEnumerable<MethodBase> ClosuresOf(Type owner, string methodName)
        {
            string marker = "<" + methodName + ">";
            List<MethodBase> closures = new List<MethodBase>();
            foreach (Type nested in owner.GetNestedTypes(AccessTools.all))
            {
                if (nested.IsDefined(typeof(CompilerGeneratedAttribute), false))
                {
                    AddClosuresReadingIdeo(nested, marker, closures);
                }
            }
            return closures;
        }

        private static void AddClosuresReadingIdeo(Type nested, string marker, List<MethodBase> into)
        {
            foreach (MethodInfo method in nested.GetMethods(AccessTools.allDeclared))
            {
                if (IsClosureReadingIdeo(method, marker))
                {
                    into.Add(method);
                }
            }
        }

        private static bool IsClosureReadingIdeo(MethodInfo method, string marker)
        {
            return method.Name.Contains(marker) && method.GetMethodBody() != null && CallsPawnIdeo(method);
        }

        private static bool CallsPawnIdeo(MethodBase method)
        {
            foreach (CodeInstruction instruction in PatchProcessor.GetOriginalInstructions(method))
            {
                if (instruction.Calls(PawnIdeo))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
