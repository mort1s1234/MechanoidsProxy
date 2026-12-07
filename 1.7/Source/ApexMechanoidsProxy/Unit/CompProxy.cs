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

        public override string CompInspectStringExtra()
        {
            return parent is Pawn proxy && proxy.Faction == Faction.OfPlayer ? NeuralLinkUtility.LinkInspectLine(proxy) : null;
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
