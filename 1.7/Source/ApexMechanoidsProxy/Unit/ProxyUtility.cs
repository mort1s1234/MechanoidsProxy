using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public static class ProxyUtility
    {
        public static bool IsProxy(this Pawn pawn)
        {
            return pawn != null && pawn.def == APMP_DefOf.APMP_Mech_Proxy;
        }

        public static void AddSpawnedGroupMates(Pawn proxy, List<Pawn> into)
        {
            MechanitorControlGroup group = proxy.GetOverseer()?.mechanitor?.GetControlGroup(proxy);
            if (group == null)
            {
                return;
            }
            foreach (Pawn mech in group.MechsForReading)
            {
                if (mech != proxy && mech.Spawned)
                {
                    into.Add(mech);
                }
            }
        }

        public static Ideo IdeoOf(Pawn pawn)
        {
            Ideo own = pawn.Ideo;
            if (own != null || !pawn.IsProxy())
            {
                return own;
            }
            return pawn.GetOverseer()?.Ideo;
        }

        public static bool CountsAsHumanlike(Pawn pawn)
        {
            return pawn.RaceProps.Humanlike || pawn.IsProxy();
        }
    }
}
