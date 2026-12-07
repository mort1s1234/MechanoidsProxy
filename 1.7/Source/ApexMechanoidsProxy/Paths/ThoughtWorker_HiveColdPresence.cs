using ApexMechanoidsProxy.Humanity;
using ApexMechanoidsProxy.Unit;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Paths
{
    public class ThoughtWorker_HiveColdPresence : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn pawn)
        {
            if (!ProxySettings.hiveDrawbacks || !pawn.Spawned || !pawn.RaceProps.Humanlike)
            {
                return ThoughtState.Inactive;
            }
            foreach (Pawn mech in pawn.Map.mapPawns.SpawnedColonyMechs)
            {
                if (!mech.IsProxy())
                {
                    continue;
                }
                ProxyPathOutcome outcome = ProxyPathUtility.ChosenOutcome(mech);
                if (outcome != null && outcome.coldPresenceRadius > 0f && mech.Position.InHorDistOf(pawn.Position, outcome.coldPresenceRadius))
                {
                    return ThoughtState.ActiveDefault;
                }
            }
            return ThoughtState.Inactive;
        }
    }
}
