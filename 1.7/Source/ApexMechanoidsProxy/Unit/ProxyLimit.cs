using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public static class ProxyLimit
    {
        public static bool Reached(Bill ownBill)
        {
            return PlayerHasProxy() || AnyProxyGestation(ownBill);
        }

        private static bool PlayerHasProxy()
        {
            foreach (Pawn pawn in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_OfPlayerFaction)
            {
                if (pawn.IsProxy())
                {
                    return true;
                }
            }
            return false;
        }

        private static bool AnyProxyGestation(Bill ownBill)
        {
            foreach (Map map in Find.Maps)
            {
                if (MapHasProxyGestation(map, ownBill))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool MapHasProxyGestation(Map map, Bill ownBill)
        {
            foreach (Building_MechGestator gestator in map.listerBuildings.AllBuildingsColonistOfClass<Building_MechGestator>())
            {
                Bill_Mech bill = gestator.ActiveMechBill;
                if (bill != null && bill != ownBill && bill.recipe == APMP_DefOf.APMP_GestateProxy
                    && bill.State != FormingState.Gathering)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
