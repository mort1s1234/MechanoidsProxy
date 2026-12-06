using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public class CompProperties_ProxyHumanity : CompProperties
    {
        public int start = -30;

        public int min = -100;

        public int max = 100;

        public CompProperties_ProxyHumanity()
        {
            compClass = typeof(CompProxyHumanity);
        }
    }
}
