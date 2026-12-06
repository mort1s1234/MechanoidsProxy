using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public class CompProperties_Proxy : CompProperties
    {
        public CompProperties_Proxy()
        {
            compClass = typeof(CompProxy);
        }
    }
}
