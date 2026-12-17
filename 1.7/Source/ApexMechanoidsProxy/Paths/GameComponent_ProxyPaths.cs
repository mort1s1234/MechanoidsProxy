using System.Collections.Generic;
using ApexMechanoidsProxy.Abilities;
using ApexMechanoidsProxy.Humanity;
using ApexMechanoidsProxy.Story;
using ApexMechanoidsProxy.Unit;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Paths
{
    public class GameComponent_ProxyPaths : GameComponent
    {
        private const int CheckInterval = 250;

        private static readonly List<Pawn> TmpProxies = new List<Pawn>();

        public GameComponent_ProxyPaths(Game game)
        {
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % CheckInterval != 0)
            {
                return;
            }
            foreach (Map map in Find.Maps)
            {
                CollectProxies(map);
                foreach (Pawn proxy in TmpProxies)
                {
                    CheckProxy(proxy, map);
                }
            }
            TmpProxies.Clear();
        }

        private static void CollectProxies(Map map)
        {
            TmpProxies.Clear();
            foreach (Pawn mech in map.mapPawns.SpawnedColonyMechs)
            {
                if (mech.IsProxy())
                {
                    TmpProxies.Add(mech);
                }
            }
        }

        private static void CheckProxy(Pawn proxy, Map map)
        {
            CompProxyArk ark = proxy.GetComp<CompProxyArk>();
            bool threat = GenHostility.AnyHostileActiveThreatToPlayer(map);
            ark?.Notify_ThreatChecked(threat);
            if (threat && ark != null && ark.LockedUntilSafe)
            {
                PathDrawbacks.FleeWithSheltered(proxy);
            }
            ChoosePathFromStory(proxy);
            ProxyPathOutcome outcome = ProxyPathUtility.ChosenOutcome(proxy);
            if (outcome == null || proxy.Downed)
            {
                return;
            }
            if (ProxySettings.hiveDrawbacks && Occurs(outcome.malfunctionMtbDays, GenDate.TicksPerDay))
            {
                PathDrawbacks.StartHiveMalfunction(proxy);
            }
            if (!ProxySettings.humanityDrawbacks)
            {
                return;
            }
            if (threat && Occurs(outcome.panicMtbHours, GenDate.TicksPerHour))
            {
                PathDrawbacks.PanicShelter(proxy, map, outcome.panicSearchRadius);
            }
            if (Occurs(outcome.bleakTalkMtbDays, GenDate.TicksPerDay))
            {
                PathDrawbacks.BleakTalk(proxy, map);
            }
        }

        private static void ChoosePathFromStory(Pawn proxy)
        {
            CompProxyHumanity humanity = proxy.GetComp<CompProxyHumanity>();
            if (humanity != null && !humanity.PathChosen && ProxyStory.TryGetPathChosenInStory(proxy, out ProxyPath path))
            {
                humanity.ChoosePath(path);
            }
        }

        private static bool Occurs(float mtb, float mtbUnit)
        {
            return mtb > 0f && Rand.MTBEventOccurs(mtb / ProxySettings.drawbackFrequency, mtbUnit, CheckInterval);
        }
    }
}
