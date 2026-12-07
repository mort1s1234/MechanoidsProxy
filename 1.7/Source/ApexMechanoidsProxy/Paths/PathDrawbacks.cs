using System.Collections.Generic;
using ApexMechanoidsProxy.Abilities;
using RimWorld;
using Verse;
using Verse.AI;

namespace ApexMechanoidsProxy.Paths
{
    public static class PathDrawbacks
    {
        private const float HurtHealthBelow = 0.5f;

        private const int FleeDistance = 24;

        private static readonly List<Pawn> TmpPawns = new List<Pawn>();

        public static void StartHiveMalfunction(Pawn proxy)
        {
            TmpPawns.Clear();
            TmpPawns.Add(proxy);
            AddGroupMates(proxy);
            bool started = false;
            foreach (Pawn pawn in TmpPawns)
            {
                if (pawn.health.hediffSet.HasHediff(APMP_DefOf.APMP_HiveMalfunction))
                {
                    continue;
                }
                if (pawn.drafter != null)
                {
                    pawn.drafter.Drafted = false;
                }
                pawn.health.AddHediff(APMP_DefOf.APMP_HiveMalfunction);
                started = true;
            }
            TmpPawns.Clear();
            if (!started)
            {
                return;
            }
            Messages.Message("APMP_HiveMalfunctionStarted".Translate(proxy.Named("PAWN")), proxy, MessageTypeDefOf.NegativeEvent);
        }

        private static void AddGroupMates(Pawn proxy)
        {
            MechanitorControlGroup group = proxy.GetOverseer()?.mechanitor?.GetControlGroup(proxy);
            if (group == null)
            {
                return;
            }
            foreach (Pawn mech in group.MechsForReading)
            {
                if (mech != proxy && mech.Spawned)
                {
                    TmpPawns.Add(mech);
                }
            }
        }

        public static void PanicShelter(Pawn proxy, Map map, float radius)
        {
            CompProxyArk ark = proxy.GetComp<CompProxyArk>();
            Ability ability = proxy.abilities?.GetAbility(APMP_DefOf.APMP_Ark);
            if (ark == null || ark.Sheltered != null || ability == null || ability.OnCooldown)
            {
                return;
            }
            Pawn target = FindHurtColonist(proxy, map, radius);
            if (target == null)
            {
                return;
            }
            ark.Notify_PanicCast();
            ability.QueueCastingJob(target, target);
            Messages.Message("APMP_ArkPanic".Translate(proxy.Named("PAWN"), target.Named("TARGET")), proxy, MessageTypeDefOf.NegativeEvent);
        }

        public static void FleeWithSheltered(Pawn proxy)
        {
            if (!proxy.Spawned || proxy.Downed || proxy.CurJobDef == JobDefOf.Flee)
            {
                return;
            }
            Thing danger = FindNearestThreat(proxy);
            Job flee = danger == null ? null : FleeUtility.FleeJob(proxy, danger, FleeDistance);
            if (flee != null)
            {
                proxy.jobs.StartJob(flee, JobCondition.InterruptForced);
            }
        }

        private static Thing FindNearestThreat(Pawn proxy)
        {
            Thing nearest = null;
            float nearestDistSq = float.MaxValue;
            foreach (IAttackTarget target in proxy.Map.attackTargetsCache.GetPotentialTargetsFor(proxy))
            {
                if (!GenHostility.IsActiveThreatToPlayer(target))
                {
                    continue;
                }
                float distSq = target.Thing.Position.DistanceToSquared(proxy.Position);
                if (distSq < nearestDistSq)
                {
                    nearest = target.Thing;
                    nearestDistSq = distSq;
                }
            }
            return nearest;
        }

        public static void BleakTalk(Pawn proxy, Map map)
        {
            TmpPawns.Clear();
            foreach (Pawn colonist in map.mapPawns.FreeColonistsSpawned)
            {
                if (colonist.needs?.mood != null)
                {
                    TmpPawns.Add(colonist);
                }
            }
            if (TmpPawns.TryRandomElement(out Pawn listener))
            {
                listener.needs.mood.thoughts.memories.TryGainMemory(APMP_DefOf.APMP_BleakTalk, proxy);
            }
            TmpPawns.Clear();
        }

        private static Pawn FindHurtColonist(Pawn proxy, Map map, float radius)
        {
            Pawn best = null;
            float bestHealth = HurtHealthBelow;
            foreach (Pawn colonist in map.mapPawns.FreeColonistsSpawned)
            {
                if (colonist.Dead || !colonist.Position.InHorDistOf(proxy.Position, radius))
                {
                    continue;
                }
                float health = colonist.Downed ? 0f : colonist.health.summaryHealth.SummaryHealthPercent;
                if (health < bestHealth)
                {
                    best = colonist;
                    bestHealth = health;
                }
            }
            return best;
        }
    }
}
