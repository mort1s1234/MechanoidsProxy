using System.Collections.Generic;
using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public class CompProperties_ProxyHumanity : CompProperties
    {
        public int start = -30;

        public int min = -100;

        public int max = 100;

        public int hiveMax = -34;

        public int humanityMin = 34;

        public bool showScale = true;

        public List<ProxyPathOutcome> outcomes = new List<ProxyPathOutcome>();

        public CompProperties_ProxyHumanity()
        {
            compClass = typeof(CompProxyHumanity);
        }

        public ProxyPathOutcome OutcomeFor(ProxyPath path)
        {
            return outcomes.Find(outcome => outcome.path == path);
        }
    }
}
