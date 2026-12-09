using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(PawnRelationUtility), nameof(PawnRelationUtility.GetRelations))]
    public static class Patch_PawnRelationUtility_ProxyRelations
    {
        public static void Postfix([HarmonyArgument("me")] Pawn pawn, Pawn other, ref IEnumerable<PawnRelationDef> __result)
        {
            if (pawn == other || (pawn.RaceProps.IsFlesh && other.RaceProps.IsFlesh))
            {
                return;
            }
            if (!pawn.IsProxy() && !other.IsProxy())
            {
                return;
            }
            if (pawn.relations == null || other.relations == null)
            {
                return;
            }
            __result = DirectRelationsBetween(pawn, other);
        }

        private static IEnumerable<PawnRelationDef> DirectRelationsBetween(Pawn pawn, Pawn other)
        {
            List<DirectPawnRelation> relations = pawn.relations.DirectRelations;
            for (int index = 0; index < relations.Count; index++)
            {
                if (relations[index].otherPawn == other)
                {
                    yield return relations[index].def;
                }
            }
        }
    }
}
