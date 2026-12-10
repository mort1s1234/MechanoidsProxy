using ApexMechanoidsProxy.Unit;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink
{
    public class HediffComp_ProxyInterference : HediffComp
    {
        private HediffCompProperties_ProxyInterference Props => (HediffCompProperties_ProxyInterference)props;

        public override string CompLabelInBracketsExtra => "APMP_ProxyInterferenceCount".Translate(parent.Severity.ToString("0").Named("COUNT")).Resolve();

        public override void CompPostTickInterval(ref float severityAdjustment, int delta)
        {
            if (!Pawn.IsHashIntervalTick(Props.recountTicks, delta))
            {
                return;
            }
            Pawn master = Pawn.IsProxy() ? Pawn.GetOverseer() : Pawn;
            int count = NeuralLinkUtility.ProxyCount(master);
            parent.Severity = count >= NeuralLinkHediffs.MinProxiesForInterference ? count : 0f;
        }
    }
}
