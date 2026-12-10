using Verse;

namespace ApexMechanoidsProxy.NeuralLink
{
    public class ProxyNeuralLinkExtension : DefModExtension
    {
        public float commandRange = 24.9f;

        public float farFactor = 0.5f;

        public float offMapFactor = 0.5f;

        public float extraProxyFactor = 0.8f;

        public int levelWithoutMaster = 5;

        public int refreshTicks = 60;
    }
}
