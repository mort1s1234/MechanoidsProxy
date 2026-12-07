using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(RitualRoleAssignments), nameof(RitualRoleAssignments.Setup))]
    public static class Patch_RitualRoleAssignments_AddProxyCandidates
    {
        internal static bool inBeginRitual;

        internal static Dialog_BeginRitual.PawnFilter beginRitualFilter;

        public static void Prefix(List<Pawn> allPawns)
        {
            Map map = allPawns.Count > 0 ? allPawns[0].MapHeld : null;
            if (!inBeginRitual || map == null)
            {
                return;
            }
            foreach (Pawn mech in map.mapPawns.SpawnedColonyMechs)
            {
                if (IsCandidate(mech) && !allPawns.Contains(mech))
                {
                    allPawns.Add(mech);
                }
            }
        }

        private static bool IsCandidate(Pawn mech)
        {
            return mech.IsProxy() && (beginRitualFilter == null || beginRitualFilter(mech, true, true));
        }
    }
}
