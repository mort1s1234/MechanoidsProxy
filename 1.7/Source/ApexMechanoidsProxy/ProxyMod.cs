using UnityEngine;
using Verse;

namespace ApexMechanoidsProxy
{
    public class ProxyMod : Mod
    {
        public ProxyMod(ModContentPack content) : base(content)
        {
            GetSettings<ProxySettings>();
        }

        public override string SettingsCategory()
        {
            return Content.Name;
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.CheckboxLabeled("APMP_Settings_ShowHumanityBar".Translate(), ref ProxySettings.showHumanityBar,
                "APMP_Settings_ShowHumanityBarDesc".Translate());
            listing.GapLine();
            listing.CheckboxLabeled("APMP_Settings_HiveDrawbacks".Translate(), ref ProxySettings.hiveDrawbacks,
                "APMP_Settings_HiveDrawbacksDesc".Translate());
            listing.CheckboxLabeled("APMP_Settings_HumanityDrawbacks".Translate(), ref ProxySettings.humanityDrawbacks,
                "APMP_Settings_HumanityDrawbacksDesc".Translate());
            listing.Label("APMP_Settings_DrawbackFrequency".Translate(ProxySettings.drawbackFrequency.ToStringPercent()),
                tooltip: "APMP_Settings_DrawbackFrequencyDesc".Translate());
            ProxySettings.drawbackFrequency = Mathf.Round(listing.Slider(ProxySettings.drawbackFrequency,
                ProxySettings.MinDrawbackFrequency, ProxySettings.MaxDrawbackFrequency) * 20f) / 20f;
            listing.End();
        }
    }
}
