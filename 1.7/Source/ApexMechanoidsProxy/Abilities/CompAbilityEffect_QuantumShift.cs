using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Abilities
{
    public class CompAbilityEffect_QuantumShift : CompAbilityEffect_PhaseSwap
    {
        private static readonly AccessTools.FieldRef<CompShield, float> ShieldEnergy = AccessTools.FieldRefAccess<CompShield, float>("energy");

        private static readonly AccessTools.FieldRef<CompShield, int> ShieldTicksToReset = AccessTools.FieldRefAccess<CompShield, int>("ticksToReset");

        private static readonly List<Pawn> TmpStunned = new List<Pawn>();

        public new CompProperties_AbilityQuantumShift Props => (CompProperties_AbilityQuantumShift)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            Pawn proxy = parent.pawn;
            Pawn master = proxy.GetOverseer();
            if (!CanSwap(master).Accepted)
            {
                return;
            }
            base.Apply(target, dest);
            StunAround(proxy);
            StunAround(master);
            RestoreShields(proxy);
            RestoreShields(master);
            GiveSync(proxy);
            GiveSync(master);
        }

        private void StunAround(Pawn center)
        {
            Map map = center.Map;
            FleckMaker.Static(center.Position, map, FleckDefOf.PsycastAreaEffect, Props.stunRadius);
            TmpStunned.Clear();
            foreach (Thing thing in GenRadial.RadialDistinctThingsAround(center.Position, map, Props.stunRadius, true))
            {
                if (thing is Pawn pawn && !pawn.Dead && pawn.HostileTo(parent.pawn))
                {
                    TmpStunned.Add(pawn);
                }
            }
            foreach (Pawn pawn in TmpStunned)
            {
                pawn.stances.stunner.StunFor(Props.stunTicks, parent.pawn);
            }
            TmpStunned.Clear();
        }

        private static void RestoreShields(Pawn pawn)
        {
            if (pawn.apparel == null)
            {
                return;
            }
            foreach (Apparel apparel in pawn.apparel.WornApparel)
            {
                CompShield shield = apparel.GetComp<CompShield>();
                if (shield != null)
                {
                    ShieldTicksToReset(shield) = -1;
                    ShieldEnergy(shield) = apparel.GetStatValue(StatDefOf.EnergyShieldEnergyMax);
                }
            }
        }

        private void GiveSync(Pawn pawn)
        {
            if (Props.syncHediff == null)
            {
                return;
            }
            Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(Props.syncHediff);
            if (existing != null)
            {
                pawn.health.RemoveHediff(existing);
            }
            pawn.health.AddHediff(Props.syncHediff);
        }
    }
}
