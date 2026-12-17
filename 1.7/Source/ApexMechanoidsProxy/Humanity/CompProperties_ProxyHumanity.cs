using System.Collections.Generic;
using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public class CompProperties_ProxyHumanity : CompProperties
    {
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
