using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public static class ProxyUtility
    {
        public static bool IsProxy(this Pawn pawn)
        {
            return pawn != null && pawn.def == APMP_DefOf.APMP_Mech_Proxy;
        }

        public static bool CountsAsHumanlike(Pawn pawn)
        {
            return pawn.RaceProps.Humanlike || pawn.IsProxy();
        }
    }
}
