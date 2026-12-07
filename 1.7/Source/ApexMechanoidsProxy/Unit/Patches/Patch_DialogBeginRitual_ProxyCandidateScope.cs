using System;
using HarmonyLib;
using RimWorld;

namespace ApexMechanoidsProxy.Unit.Patches
{
    [HarmonyPatch(typeof(Dialog_BeginRitual), nameof(Dialog_BeginRitual.CreateRitualRoleAssignments))]
    public static class Patch_DialogBeginRitual_ProxyCandidateScope
    {
        public static void Prefix(Dialog_BeginRitual.PawnFilter filter)
        {
            Patch_RitualRoleAssignments_AddProxyCandidates.inBeginRitual = true;
            Patch_RitualRoleAssignments_AddProxyCandidates.beginRitualFilter = filter;
        }

        public static Exception Finalizer(Exception __exception)
        {
            Patch_RitualRoleAssignments_AddProxyCandidates.inBeginRitual = false;
            Patch_RitualRoleAssignments_AddProxyCandidates.beginRitualFilter = null;
            return __exception;
        }
    }
}
