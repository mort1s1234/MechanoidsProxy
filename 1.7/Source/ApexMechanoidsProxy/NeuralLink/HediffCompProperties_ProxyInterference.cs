using Verse;

namespace ApexMechanoidsProxy.NeuralLink
{
    public class HediffCompProperties_ProxyInterference : HediffCompProperties
    {
        public int recountTicks = 250;

        public HediffCompProperties_ProxyInterference()
        {
            compClass = typeof(HediffComp_ProxyInterference);
        }
    }
}
