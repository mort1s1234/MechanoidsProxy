using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(RitualRoleAssignments), nameof(RitualRoleAssignments.Setup))]
    public static class Patch_RitualRoleAssignments_AddProxyCandidates
    {
        public static void Prefix(List<Pawn> allPawns)
        {
            Map map = allPawns.Count > 0 ? allPawns[0].MapHeld : null;
            if (map == null)
            {
                return;
            }
            foreach (Pawn mech in map.mapPawns.SpawnedColonyMechs)
            {
                if (mech.IsProxy() && !allPawns.Contains(mech))
                {
                    allPawns.Add(mech);
                }
            }
        }
    }
}
