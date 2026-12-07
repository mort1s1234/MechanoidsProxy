using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Abilities
{
    public class CompProperties_AbilityPanopticon : CompProperties_AbilityEffect
    {
        public HediffDef groupHediff;

        public HediffDef markHediff;

        public CompProperties_AbilityPanopticon()
        {
            compClass = typeof(CompAbilityEffect_Panopticon);
        }
    }
}
