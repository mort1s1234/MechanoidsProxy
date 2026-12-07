using System.Collections.Generic;
using System.Text;
using ApexMechanoidsProxy.Unit;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink
{
    public class Alert_ProxyWithoutMaster : Alert
    {
        private readonly List<Pawn> targets = new List<Pawn>();

        public Alert_ProxyWithoutMaster()
        {
            defaultLabel = "APMP_AlertProxyWithoutMaster".Translate();
            defaultPriority = AlertPriority.High;
            requireBiotech = true;
        }

        public override AlertReport GetReport()
        {
            targets.Clear();
            foreach (Map map in Find.Maps)
            {
                CollectTargets(map);
            }
            return AlertReport.CulpritsAre(targets);
        }

        public override TaggedString GetExplanation()
        {
            StringBuilder text = new StringBuilder("APMP_AlertProxyWithoutMasterDesc".Translate().Resolve());
            text.Append(":");
            foreach (Pawn proxy in targets)
            {
                text.Append("\n  - ").Append(proxy.LabelCap);
            }
            return text.ToString();
        }

        private void CollectTargets(Map map)
        {
            foreach (Pawn mech in map.mapPawns.SpawnedColonyMechs)
            {
                if (mech.IsProxy() && !NeuralLinkUtility.MasterOnSameMap(mech))
                {
                    targets.Add(mech);
                }
            }
        }
    }
}
