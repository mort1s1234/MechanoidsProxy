using System.Collections.Generic;
using ApexMechanoidsProxy.NeuralLink;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public class CompProxy : ThingComp
    {
        private Pawn cachedMaster;

        private float cachedFactor;

        private int cachedTick = -1;

        private Pawn mirroredMaster;

        private int mirroredDisabledCount = -1;

        private List<WorkTypeDef> mergedDisabled;

        private List<WorkTypeDef> mergedDisabledPermanent;

        public Pawn Master
        {
            get
            {
                RefreshLink();
                return cachedMaster;
            }
        }

        public float LinkFactor
        {
            get
            {
                RefreshLink();
                return cachedFactor;
            }
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (parent is Pawn proxy)
            {
                ProxyTrackers.EnsureBioTrackers(proxy);
            }
        }

        public override void CompTickInterval(int delta)
        {
            Pawn proxy = (Pawn)parent;
            if (!proxy.IsHashIntervalTick(NeuralLinkUtility.Settings(proxy).refreshTicks, delta))
            {
                return;
            }
            cachedTick = -1;
            RefreshLink();
            NeuralLinkHediffs.Sync(proxy, cachedMaster, cachedFactor);
            SyncMirroredWorkTypes(proxy);
        }

        public override string CompInspectStringExtra()
        {
            return parent is Pawn proxy && proxy.Faction == Faction.OfPlayer ? NeuralLinkUtility.LinkInspectLine(proxy) : null;
        }

        public void MergeMasterDisabledWorkTypes(List<WorkTypeDef> disabled, bool permanentOnly)
        {
            List<WorkTypeDef> alreadyMerged = permanentOnly ? mergedDisabledPermanent : mergedDisabled;
            if (mirroredMaster == null || ReferenceEquals(disabled, alreadyMerged))
            {
                return;
            }
            List<WorkTypeDef> masterDisabled = mirroredMaster.GetDisabledWorkTypes(true);
            for (int workIndex = 0; workIndex < masterDisabled.Count; workIndex++)
            {
                if (!disabled.Contains(masterDisabled[workIndex]))
                {
                    disabled.Add(masterDisabled[workIndex]);
                }
            }
            if (permanentOnly)
            {
                mergedDisabledPermanent = disabled;
            }
            else
            {
                mergedDisabled = disabled;
            }
        }

        private void SyncMirroredWorkTypes(Pawn proxy)
        {
            int disabledCount = cachedMaster == null ? -1 : cachedMaster.GetDisabledWorkTypes(true).Count;
            if (cachedMaster == mirroredMaster && disabledCount == mirroredDisabledCount)
            {
                return;
            }
            mirroredMaster = cachedMaster;
            mirroredDisabledCount = disabledCount;
            mergedDisabled = null;
            mergedDisabledPermanent = null;
            proxy.Notify_DisabledWorkTypesChanged();
        }

        private void RefreshLink()
        {
            int now = Find.TickManager.TicksGame;
            Pawn proxy = (Pawn)parent;
            if (cachedTick >= 0 && now - cachedTick < NeuralLinkUtility.Settings(proxy).refreshTicks)
            {
                return;
            }
            cachedTick = now;
            cachedMaster = proxy.GetOverseer();
            cachedFactor = cachedMaster == null ? 0f : NeuralLinkUtility.ComputeFactor(proxy, cachedMaster);
        }
    }
}
