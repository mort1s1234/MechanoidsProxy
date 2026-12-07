using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public class CompProxyHumanity : ThingComp
    {
        private int humanity;

        private bool pathChosen;

        private ProxyPath chosenPath;

        private HumanityGizmo gizmo;

        public CompProperties_ProxyHumanity Props => (CompProperties_ProxyHumanity)props;

        public int Humanity => humanity;

        public ProxyPath Path
        {
            get
            {
                if (humanity <= Props.hiveMax)
                {
                    return ProxyPath.Hive;
                }
                return humanity >= Props.humanityMin ? ProxyPath.Humanity : ProxyPath.Symbiosis;
            }
        }

        public bool PathChosen => pathChosen;

        public ProxyPathOutcome ChosenOutcome => pathChosen ? Props.OutcomeFor(chosenPath) : null;

        public bool HasChosen(ProxyPath path)
        {
            return pathChosen && chosenPath == path;
        }

        public override void Initialize(CompProperties props)
        {
            base.Initialize(props);
            humanity = Props.start;
        }

        public void Change(int delta)
        {
            humanity = Mathf.Clamp(humanity + delta, Props.min, Props.max);
        }

        public void ChoosePathByScale()
        {
            ChoosePath(Path);
        }

        public void ChoosePath(ProxyPath path)
        {
            if (pathChosen || !(parent is Pawn proxy))
            {
                return;
            }
            pathChosen = true;
            chosenPath = path;
            ProxyPathOutcome outcome = Props.OutcomeFor(path);
            if (outcome != null && proxy.abilities != null)
            {
                outcome.removeAbilities.ForEach(proxy.abilities.RemoveAbility);
                outcome.grantAbilities.ForEach(proxy.abilities.GainAbility);
            }
            Messages.Message("APMP_PathChosen".Translate(proxy.Named("PAWN"), ("APMP_Path_" + path).Translate().Named("PATH")),
                proxy, MessageTypeDefOf.PositiveEvent);
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (!(parent is Pawn proxy) || !proxy.IsColonyMechPlayerControlled)
            {
                yield break;
            }
            if (Props.showScale)
            {
                if (gizmo == null)
                {
                    gizmo = new HumanityGizmo(this);
                }
                yield return gizmo;
            }
            if (DebugSettings.ShowDevGizmos && !pathChosen)
            {
                yield return new Command_Action
                {
                    defaultLabel = "DEV: Choose path by scale",
                    action = ChoosePathByScale
                };
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref humanity, "APMP_humanity", Props.start);
            Scribe_Values.Look(ref pathChosen, "APMP_pathChosen");
            Scribe_Values.Look(ref chosenPath, "APMP_chosenPath");
        }
    }
}
