using UnityEngine;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink
{
    public static class NeuralLinkHediffs
    {
        public const int MinProxiesForInterference = 2;

        public static void Sync(Pawn proxy, Pawn master, float factor)
        {
            SyncLink(proxy, master, factor);
            int count = NeuralLinkUtility.ProxyCount(master);
            if (count >= MinProxiesForInterference)
            {
                SetSeverity(proxy, APMP_DefOf.APMP_ProxyInterference, count);
                SetSeverity(master, APMP_DefOf.APMP_ProxyInterference, count);
            }
        }

        private static void SyncLink(Pawn proxy, Pawn master, float factor)
        {
            if (master != null)
            {
                SetSeverity(proxy, APMP_DefOf.APMP_NeuralLink, factor);
                return;
            }
            Hediff link = proxy.health.hediffSet.GetFirstHediffOfDef(APMP_DefOf.APMP_NeuralLink);
            if (link != null)
            {
                proxy.health.RemoveHediff(link);
            }
        }

        private static void SetSeverity(Pawn pawn, HediffDef def, float severity)
        {
            Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(def);
            if (hediff == null)
            {
                hediff = HediffMaker.MakeHediff(def, pawn);
                hediff.Severity = severity;
                pawn.health.AddHediff(hediff);
                return;
            }
            if (!Mathf.Approximately(hediff.Severity, severity))
            {
                hediff.Severity = severity;
            }
        }
    }
}
