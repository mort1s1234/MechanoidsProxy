using Verse;

namespace ApexMechanoidsProxy.Abilities
{
    public class CompProperties_AbilityQuantumShift : CompProperties_AbilityPhaseSwap
    {
        public float stunRadius = 3.9f;

        public int stunTicks = 180;

        public HediffDef syncHediff;

        public CompProperties_AbilityQuantumShift()
        {
            compClass = typeof(CompAbilityEffect_QuantumShift);
        }
    }
}
