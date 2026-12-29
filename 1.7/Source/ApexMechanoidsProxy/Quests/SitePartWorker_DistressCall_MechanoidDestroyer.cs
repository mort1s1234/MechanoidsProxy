using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.BaseGen;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace ApexMechanoidsProxy.Quests
{
    public class SitePartWorker_DistressCall_MechanoidDestroyer : SitePartWorker_DistressCall
    {
        public bool generateDefenders = true;
        public bool requiresRoof;
        private const float CorpsePointFactor = 0.33f;
        private const int SpawnRadius = 20;
        private static readonly SimpleCurve MechanoidsPointsModifierCurve = new SimpleCurve
        {
            new CurvePoint(100f, 100f),
            new CurvePoint(500f, 250f),
            new CurvePoint(1000f, 500f),
            new CurvePoint(5000f, 2500f),
            new CurvePoint(10000f, 5000f)
        };

        public override void PostMapGenerate(Map map)
        {
            Site site = map.Parent as Site;
            Faction faction = site?.Faction ?? Find.FactionManager.RandomEnemyFaction();
            if (faction != null && faction.IsPlayer)
            {
                faction = Find.FactionManager.RandomEnemyFaction();
            }
            Faction mechFaction = Faction.OfMechanoids;
            if (mechFaction == null)
            {
                Log.Error("SitePartWorker_DistressCall_MechanoidDestroyer: Faction.OfMechanoids is null.");
                return;
            }
            List<Pawn> list = PawnGroupMakerUtility.GeneratePawns(new PawnGroupMakerParms
            {
                faction = faction,
                groupKind = PawnGroupKindDefOf.Settlement,
                points = SymbolResolver_Settlement.DefaultPawnsPoints.RandomInRange * CorpsePointFactor,
                tile = map.Tile
            }).ToList();
            float num = mechFaction.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat) * 1.05f;
            float num2 = Mathf.Max(MechanoidsPointsModifierCurve.Evaluate(site.desiredThreatPoints), num);
            List<Pawn> mechanoids = PawnGroupMakerUtility.GeneratePawns(new PawnGroupMakerParms
            {
                groupKind = PawnGroupKindDefOf.Combat,
                points = Rand.Range(num, num2 * CorpsePointFactor),
                faction = mechFaction,
                tile = map.Tile,
                raidStrategy = RaidStrategyDefOf.ImmediateAttack
            }).ToList();
            List<Pawn> list2 = PawnGroupMakerUtility.GeneratePawns(new PawnGroupMakerParms
            {
                groupKind = PawnGroupKindDefOf.Combat,
                points = num2,
                faction = mechFaction,
                tile = map.Tile,
                raidStrategy = RaidStrategyDefOf.ImmediateAttack
            }).ToList();
            DistressCallUtility.SpawnCorpses(map, mechanoids, list, map.Center, SpawnRadius * 3);
            DistressCallUtility.SpawnCorpses(map, list, mechanoids.Concat(list2), map.Center, SpawnRadius * 2);
            DistressCallUtility.SpawnPawns(map, list2, map.Center, SpawnRadius * 3);
            if (generateDefenders)
            {
                List<Pawn> defenders = PawnGroupMakerUtility.GeneratePawns(new PawnGroupMakerParms
                {
                    faction = faction,
                    groupKind = PawnGroupKindDefOf.Settlement,
                    points = SymbolResolver_Settlement.DefaultPawnsPoints.RandomInRange,
                    tile = map.Tile
                }).ToList();
                DistressCallUtility.SpawnPawns(map, defenders, map.Center, SpawnRadius);
                LordMaker.MakeNewLord(faction, new LordJob_DefendBase(faction, map.Center, 25000), map, defenders);
            }
        }
    }
}
