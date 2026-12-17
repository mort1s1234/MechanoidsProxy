using System;
using HarmonyLib;
using Verse;

namespace ApexMechanoidsProxy.ModCompat
{
    public static class ApexMechanoidsCompat
    {
        private const string PackageId = "Mortis.ApexMechanoids";

        public static Type CallMulBossgroupEffect()
        {
            return ModsConfig.IsActive(PackageId) ? AccessTools.TypeByName("ApexMechanoids.CompUseEffect_CallMulBossgroup") : null;
        }
    }
}
