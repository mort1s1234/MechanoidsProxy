using Verse;

namespace ApexMechanoidsProxy.NeuralLink
{
    public class Hediff_NeuralLink : HediffWithComps
    {
        public override string LabelInBrackets => Severity.ToStringPercent();
    }
}
