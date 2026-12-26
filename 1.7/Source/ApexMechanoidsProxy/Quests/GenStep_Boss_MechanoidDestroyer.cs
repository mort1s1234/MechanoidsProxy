using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Quests
{
    public class GenStep_Boss_MechanoidDestroyer : GenStep
    {
        public IntRange nearPawnCountRange = new IntRange(3, 5);
        private int MinRoomCells = 225;
        private static readonly FloatRange ExcludeBiologicalAgeRange = new FloatRange(0f, 250f);
        public override int SeedPart => 792525401;

        public override void Generate(Map map, GenStepParams parms)
        {
            PawnKindDef bossKind = APMP_DefOf.APMP_MechKind_Proxy;
            PawnKindDef nearPawnKind = PawnKindDefOf.Mech_Scyther;
            Faction faction = Faction.OfMechanoids;

            TraverseParms traverseParams = TraverseParms.For(TraverseMode.NoPassClosedDoors).WithFenceblocked(forceFenceblocked: true);
            List<CellRect> usedRects = MapGenerator.GetOrGenerateVar<List<CellRect>>("UsedRects");
            if (RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith(x => x.Standable(map) && !x.Fogged(map) && map.reachability.CanReachMapEdge(x, traverseParams) && x.GetRoom(map).CellCount >= MinRoomCells && !usedRects.Any(ur => ur.Contains(x)), map, out var result))
            {
                List<Pawn> list = new List<Pawn>();
                PawnGenerationRequest request = new PawnGenerationRequest(bossKind, faction, PawnGenerationContext.NonPlayer, map.Tile)
                {
                    ExcludeBiologicalAgeRange = ExcludeBiologicalAgeRange
                };
                Pawn item = PawnGenerator.GeneratePawn(request);
                list.Add(item);
                int randomInRange = nearPawnCountRange.RandomInRange;
                for (int num = 0; num < randomInRange; num++)
                {
                    request = new PawnGenerationRequest(nearPawnKind, faction, PawnGenerationContext.NonPlayer, map.Tile);
                    item = PawnGenerator.GeneratePawn(request);
                    list.Add(item);
                }
                for (int num2 = 0; num2 < list.Count; num2++)
                {
                    IntVec3 loc = CellFinder.RandomSpawnCellForPawnNear(result, map, 10);
                    GenSpawn.Spawn(list[num2], loc, map, Rot4.Random);
                }
            }
        }
    }
}
