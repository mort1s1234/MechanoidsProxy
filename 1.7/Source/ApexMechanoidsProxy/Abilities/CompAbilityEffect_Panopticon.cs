using System.Collections.Generic;
using ApexMechanoidsProxy.Unit;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Abilities
{
    public class CompAbilityEffect_Panopticon : CompAbilityEffect
    {
        private static readonly List<Pawn> TmpPawns = new List<Pawn>();

        private new CompProperties_AbilityPanopticon Props => (CompProperties_AbilityPanopticon)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Pawn proxy = parent.pawn;
            Map map = proxy.Map;
            if (map == null)
            {
                return;
            }
            int marked = MarkEnemies(map);
            LinkGroup(proxy);
            Messages.Message("APMP_PanopticonCast".Translate(proxy.Named("PAWN"), marked.Named("COUNT")), proxy, MessageTypeDefOf.PositiveEvent);
        }

        private int MarkEnemies(Map map)
        {
            TmpPawns.Clear();
            foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
            {
                if (GenHostility.IsActiveThreatToPlayer(pawn))
                {
                    TmpPawns.Add(pawn);
                }
            }
            foreach (Pawn enemy in TmpPawns)
            {
                map.fogGrid.Unfog(enemy.Position);
                Refresh(enemy, Props.markHediff);
            }
            int count = TmpPawns.Count;
            TmpPawns.Clear();
            return count;
        }

        private void LinkGroup(Pawn proxy)
        {
            TmpPawns.Clear();
            TmpPawns.Add(proxy);
            ProxyUtility.AddSpawnedGroupMates(proxy, TmpPawns);
            foreach (Pawn mech in TmpPawns)
            {
                Refresh(mech, Props.groupHediff);
            }
            TmpPawns.Clear();
        }

        private static void Refresh(Pawn pawn, HediffDef def)
        {
            if (def == null)
            {
                return;
            }
            Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(def);
            if (existing != null)
            {
                pawn.health.RemoveHediff(existing);
            }
            pawn.health.AddHediff(def);
        }
    }
}
