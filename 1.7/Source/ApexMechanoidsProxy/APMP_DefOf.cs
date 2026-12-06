using RimWorld;
using Verse;

namespace ApexMechanoidsProxy
{
    [DefOf]
    public static class APMP_DefOf
    {
        public static ThingDef APMP_Mech_Proxy;

        public static RecipeDef APMP_GestateProxy;

        static APMP_DefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(APMP_DefOf));
        }
    }
}
