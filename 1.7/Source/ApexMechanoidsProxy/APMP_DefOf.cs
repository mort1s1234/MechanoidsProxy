using RimWorld;
using Verse;

namespace ApexMechanoidsProxy
{
    [DefOf]
    public static class APMP_DefOf
    {
        public static ThingDef APMP_Mech_Proxy;

        public static RecipeDef APMP_GestateProxy;

        public static AbilityDef APMP_Ark;

        public static HediffDef APMP_HiveMalfunction;

        public static HediffDef APMP_NeuralLink;

        public static HediffDef APMP_ProxyInterference;

        public static ThoughtDef APMP_BleakTalk;

        static APMP_DefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(APMP_DefOf));
        }
    }
}
