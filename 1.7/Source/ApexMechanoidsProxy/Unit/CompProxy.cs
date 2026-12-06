using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public class CompProxy : ThingComp
    {
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (parent is Pawn proxy)
            {
                ProxyTrackers.EnsureBioTrackers(proxy);
            }
        }
    }
}
