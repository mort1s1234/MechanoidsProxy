using HarmonyLib;
using Verse;

namespace ApexMechanoidsProxy
{
    [StaticConstructorOnStartup]
    public static class Main_HarmonyInitializer
    {
        public const string HarmonyId = "Mortis.ApexMechanoidsProxy";

        static Main_HarmonyInitializer()
        {
            Harmony harmony = new Harmony(HarmonyId);
            harmony.PatchAll(typeof(Main_HarmonyInitializer).Assembly);
        }
    }
}
