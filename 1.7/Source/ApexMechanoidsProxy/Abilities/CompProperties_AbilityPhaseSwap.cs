using RimWorld;

namespace ApexMechanoidsProxy.Abilities
{
    public class CompProperties_AbilityPhaseSwap : CompProperties_AbilityEffect
    {
        public float range = 19.9f;

        public CompProperties_AbilityPhaseSwap()
        {
            compClass = typeof(CompAbilityEffect_PhaseSwap);
        }
    }
}
