using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public class CompProxyHumanity : ThingComp
    {
        private int humanity;

        private HumanityGizmo gizmo;

        public CompProperties_ProxyHumanity Props => (CompProperties_ProxyHumanity)props;

        public int Humanity => humanity;

        public ProxyPath Path
        {
            get
            {
                if (humanity <= Props.hiveMax)
                {
                    return ProxyPath.Hive;
                }
                return humanity >= Props.humanityMin ? ProxyPath.Humanity : ProxyPath.Symbiosis;
            }
        }

        public override void Initialize(CompProperties props)
        {
            base.Initialize(props);
            humanity = Props.start;
        }

        public void Change(int delta)
        {
            humanity = Mathf.Clamp(humanity + delta, Props.min, Props.max);
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (!Props.showScale || !(parent is Pawn proxy) || !proxy.IsColonyMechPlayerControlled)
            {
                yield break;
            }
            if (gizmo == null)
            {
                gizmo = new HumanityGizmo(this);
            }
            yield return gizmo;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref humanity, "APMP_humanity", Props.start);
        }
    }
}
