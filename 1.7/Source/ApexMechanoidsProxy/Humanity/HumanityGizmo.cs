using System.Collections.Generic;
using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public class HumanityGizmo : Gizmo_Slider
    {
        private readonly CompProxyHumanity humanity;

        public HumanityGizmo(CompProxyHumanity humanity)
        {
            this.humanity = humanity;
        }

        protected override float Target
        {
            get => ValuePercent;
            set
            {
            }
        }

        protected override float ValuePercent => ToPercent(humanity.Humanity);

        protected override string Title => "APMP_HumanityTitle".Translate();

        protected override string BarLabel => humanity.Humanity.ToString("+0;-0;0");

        protected override bool DraggingBar
        {
            get => false;
            set
            {
            }
        }

        protected override IEnumerable<float> GetBarThresholds()
        {
            yield return ToPercent(humanity.Props.hiveMax);
            yield return ToPercent(humanity.Props.humanityMin);
        }

        protected override string GetTooltip()
        {
            string path = ("APMP_Path_" + humanity.Path).Translate();
            return "APMP_HumanityTip".Translate(humanity.Humanity.Named("VALUE"), path.Named("PATH"));
        }

        private float ToPercent(int value)
        {
            CompProperties_ProxyHumanity props = humanity.Props;
            return (float)(value - props.min) / (props.max - props.min);
        }
    }
}
