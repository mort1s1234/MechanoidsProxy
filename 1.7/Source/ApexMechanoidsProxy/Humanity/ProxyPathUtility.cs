using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public static class ProxyPathUtility
    {
        public const float VanillaCommandRange = 24.9f;

        public static ProxyPathOutcome ChosenOutcome(Pawn proxy)
        {
            return proxy.GetComp<CompProxyHumanity>()?.ChosenOutcome;
        }

        public static bool HasChosen(Pawn proxy, ProxyPath path)
        {
            CompProxyHumanity humanity = proxy.GetComp<CompProxyHumanity>();
            return humanity != null && humanity.HasChosen(path);
        }

        public static float CommandRangeOf(Pawn mechanitor)
        {
            float range = VanillaCommandRange;
            if (mechanitor?.mechanitor == null)
            {
                return range;
            }
            foreach (Pawn mech in mechanitor.mechanitor.OverseenPawns)
            {
                ProxyPathOutcome outcome = mech.def == APMP_DefOf.APMP_Mech_Proxy ? ChosenOutcome(mech) : null;
                if (outcome != null && outcome.commandRange > range)
                {
                    range = outcome.commandRange;
                }
            }
            return range;
        }
    }
}
