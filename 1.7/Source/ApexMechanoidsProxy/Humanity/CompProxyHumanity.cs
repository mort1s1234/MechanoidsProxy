using System.Collections.Generic;
using ApexMechanoidsProxy.Paths;
using ApexMechanoidsProxy.Story;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Humanity
{
    public class CompProxyHumanity : ThingComp
    {
        private bool pathChosen;

        private ProxyPath chosenPath;

        public CompProperties_ProxyHumanity Props => (CompProperties_ProxyHumanity)props;

        public bool PathChosen => pathChosen;

        public ProxyPathOutcome ChosenOutcome => pathChosen ? Props.OutcomeFor(chosenPath) : null;

        public bool HasChosen(ProxyPath path)
        {
            return pathChosen && chosenPath == path;
        }

        public void ChoosePathByHumanity()
        {
            if (parent is Pawn proxy)
            {
                ChoosePath(ProxyStory.PathByHumanity(proxy));
            }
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
            SwapAbilities(proxy, outcome?.removeAbilities, outcome?.grantAbilities);
            Messages.Message("APMP_PathChosen".Translate(proxy.Named("PAWN"), ("APMP_Path_" + path).Translate().Named("PATH")),
                proxy, MessageTypeDefOf.PositiveEvent);
        }

        public void ResetPath()
        {
            if (!pathChosen || !(parent is Pawn proxy))
            {
                return;
            }
            ProxyPathOutcome outcome = ChosenOutcome;
            SwapAbilities(proxy, outcome?.grantAbilities, outcome?.removeAbilities);
            pathChosen = false;
            ProxyStory.ClearPathFlags(proxy);
        }

        private static void SwapAbilities(Pawn proxy, List<AbilityDef> remove, List<AbilityDef> grant)
        {
            if (proxy.abilities == null)
            {
                return;
            }
            remove?.ForEach(proxy.abilities.RemoveAbility);
            grant?.ForEach(proxy.abilities.GainAbility);
        }

        public override void PostDraw()
        {
            base.PostDraw();
            if (parent is Pawn proxy && HasChosen(ProxyPath.Hive))
            {
                HiveRelay.DrawRing(proxy);
            }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (!DebugSettings.ShowDevGizmos || !(parent is Pawn proxy) || !proxy.IsColonyMechPlayerControlled)
            {
                yield break;
            }
            foreach (Gizmo dev in ProxyDevGizmos.For(this, proxy))
            {
                yield return dev;
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref pathChosen, "APMP_pathChosen");
            Scribe_Values.Look(ref chosenPath, "APMP_chosenPath");
        }
    }
}
