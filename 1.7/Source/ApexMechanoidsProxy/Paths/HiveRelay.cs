using System.Collections.Generic;
using ApexMechanoidsProxy.Humanity;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Paths
{
    // A Hive proxy relays its mechanitor's commands like an Apex boss: every mech of the same
    // mechanitor near it can be commanded, also while the mechanitor is on another map.
    public static class HiveRelay
    {
        public static float RangeOf(Pawn proxy)
        {
            ProxyPathOutcome outcome = ProxyPathUtility.ChosenOutcome(proxy);
            if (outcome == null || outcome.relayRange <= 0f || !proxy.Spawned
                || proxy.health.hediffSet.HasHediff(APMP_DefOf.APMP_HiveMalfunction))
            {
                return 0f;
            }
            Pawn overseer = proxy.GetOverseer();
            if (overseer == null)
            {
                return 0f;
            }
            return overseer.MapHeld == proxy.MapHeld ? outcome.relayRange : outcome.relayRangeOffMap;
        }

        public static bool Covers(Pawn mech, LocalTargetInfo target)
        {
            List<Pawn> overseen = mech.GetOverseer()?.mechanitor?.OverseenPawns;
            if (overseen == null)
            {
                return false;
            }
            for (int index = 0; index < overseen.Count; index++)
            {
                Pawn relay = overseen[index];
                if (relay.def != APMP_DefOf.APMP_Mech_Proxy || relay.MapHeld != mech.MapHeld)
                {
                    continue;
                }
                float range = RangeOf(relay);
                if (range > 0f && (relay == mech || relay.Position.InHorDistOf(target.Cell, range)))
                {
                    return true;
                }
            }
            return false;
        }

        public static void DrawRing(Pawn proxy)
        {
            Pawn overseer = proxy.GetOverseer();
            if (overseer?.mechanitor == null || !overseer.mechanitor.AnySelectedDraftedMechs)
            {
                return;
            }
            float range = RangeOf(proxy);
            if (range > 0f)
            {
                GenDraw.DrawRadiusRing(proxy.Position, range);
            }
        }
    }
}
