using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Abilities
{
    public class CompAbilityEffect_PhaseSwap : CompAbilityEffect
    {
        public new CompProperties_AbilityPhaseSwap Props => (CompProperties_AbilityPhaseSwap)props;

        public override bool GizmoDisabled(out string reason)
        {
            AcceptanceReport report = CanSwap(parent.pawn.GetOverseer());
            reason = report.Reason;
            return !report.Accepted;
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            AcceptanceReport report = CanSwap(parent.pawn.GetOverseer());
            if (!report.Accepted && throwMessages)
            {
                Messages.Message(report.Reason, parent.pawn, MessageTypeDefOf.RejectInput, false);
            }
            return report.Accepted && base.Valid(target, throwMessages);
        }

        public override void OnGizmoUpdate()
        {
            if (parent.pawn.Spawned)
            {
                GenDraw.DrawRadiusRing(parent.pawn.Position, Props.range);
            }
        }

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Pawn proxy = parent.pawn;
            Pawn master = proxy.GetOverseer();
            if (!CanSwap(master).Accepted)
            {
                return;
            }
            Map map = proxy.Map;
            IntVec3 proxyCell = proxy.Position;
            IntVec3 masterCell = master.Position;
            parent.AddEffecterToMaintain(EffecterDefOf.Skip_Entry.Spawn(proxyCell, map), proxyCell, 60);
            parent.AddEffecterToMaintain(EffecterDefOf.Skip_Exit.Spawn(masterCell, map), masterCell, 60);
            proxy.Position = masterCell;
            master.Position = proxyCell;
            proxy.Notify_Teleported();
            master.Notify_Teleported();
            UnfogAround(proxy);
            UnfogAround(master);
        }

        protected AcceptanceReport CanSwap(Pawn master)
        {
            Pawn proxy = parent.pawn;
            if (master == null)
            {
                return "APMP_PhaseSwapNoMaster".Translate();
            }
            if (!proxy.Spawned || !master.Spawned || master.Map != proxy.Map)
            {
                return "APMP_PhaseSwapMasterAway".Translate(master.Named("MASTER"));
            }
            if (!master.Position.InHorDistOf(proxy.Position, Props.range))
            {
                return "APMP_PhaseSwapOutOfRange".Translate(master.Named("MASTER"));
            }
            return true;
        }

        private static void UnfogAround(Pawn pawn)
        {
            if (pawn.Faction == Faction.OfPlayer && pawn.Position.Fogged(pawn.Map))
            {
                FloodFillerFog.FloodUnfog(pawn.Position, pawn.Map);
            }
        }
    }
}
