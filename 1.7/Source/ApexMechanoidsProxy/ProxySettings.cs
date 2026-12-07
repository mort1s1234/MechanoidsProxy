using Verse;

namespace ApexMechanoidsProxy
{
    public class ProxySettings : ModSettings
    {
        public const float MinDrawbackFrequency = 0.25f;

        public const float MaxDrawbackFrequency = 4f;

        public static bool showHumanityBar = true;

        public static bool hiveDrawbacks = true;

        public static bool humanityDrawbacks = true;

        public static float drawbackFrequency = 1f;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref showHumanityBar, "APMP_showHumanityBar", true);
            Scribe_Values.Look(ref hiveDrawbacks, "APMP_hiveDrawbacks", true);
            Scribe_Values.Look(ref humanityDrawbacks, "APMP_humanityDrawbacks", true);
            Scribe_Values.Look(ref drawbackFrequency, "APMP_drawbackFrequency", 1f);
        }
    }
}
