using RimWorld;
using Verse;

namespace ApexMechanoidsProxy
{
    [DefOf]
    public static class APMP_DefOf
    {
        public static ThingDef APMP_CrashedSpecialTransport;

        public static ThingDef APMP_EchoTerminal;

        public static ThingDef APMP_EchoCore;

        public static ThingDef APMP_Mech_Proxy;

        public static PawnKindDef APMP_MechKind_Proxy;

        public static RecipeDef APMP_GestateProxy;

        public static AbilityDef APMP_Ark;

        public static HediffDef APMP_HiveMalfunction;

        public static HediffDef APMP_NeuralLink;

        public static HediffDef APMP_ProxyInterference;

        public static ThoughtDef APMP_BleakTalk;

        public static LayoutDef APMP_MechanoidOutpost;

        public static LayoutDef APMP_MechanoidOutpost_Loot;

        public static LayoutDef APMP_MechanoidFieldOutpost;

        public static SitePartDef APMP_Site_MechanoidDestroyer;

        public static SitePartDef APMP_Site_MechanoidFieldOutpost;

        public static SitePartDef APMP_Site_SteelRaiders;

        static APMP_DefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(APMP_DefOf));
        }
    }
}
