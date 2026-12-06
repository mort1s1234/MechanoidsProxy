using UnityEngine;
using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public class CompProxyHumanity : ThingComp
    {
        private int humanity;

        public CompProperties_ProxyHumanity Props => (CompProperties_ProxyHumanity)props;

        public int Humanity => humanity;

        public override void Initialize(CompProperties props)
        {
            base.Initialize(props);
            humanity = Props.start;
        }

        public void Change(int delta)
        {
            humanity = Mathf.Clamp(humanity + delta, Props.min, Props.max);
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref humanity, "APMP_humanity", Props.start);
        }
    }
}
