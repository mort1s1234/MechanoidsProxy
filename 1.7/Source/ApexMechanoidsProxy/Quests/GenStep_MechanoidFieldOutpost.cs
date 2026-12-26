using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Quests
{
    public class GenStep_MechanoidFieldOutpost : GenStep_LargeRuins
    {
		private bool placedLayout;
		public override int SeedPart => 79884799;
		protected override int RegionSize => 45;
		protected override FloatRange DefaultMapFillPercentRange => new FloatRange(0.6f, 0.75f);
		protected override FloatRange MergeRange => new FloatRange(1f, 1f);
		protected override int MoveRangeLimit => 6;
		protected override int ContractLimit => 6;
		protected override int MinRegionSize => 15;
		protected override IntRange RuinsMinMaxRange => new IntRange(2, 6);
		protected override LayoutDef LayoutDef => APMP_DefOf.APMP_MechanoidOutpost;
		protected override Faction Faction => Faction.OfMechanoids;

		public override void Generate(Map map, GenStepParams parms)
		{
			placedLayout = false;
			base.Generate(map, parms);
		}

		protected override LayoutStructureSketch GenerateAndSpawn(CellRect rect, Map map, GenStepParams parms, LayoutDef layoutDef)
		{
			if (!placedLayout)
			{
				placedLayout = true;
				layoutDef = APMP_DefOf.APMP_MechanoidFieldOutpost;
				MapGenerator.SetVar("SpawnRect", rect.ExpandedBy(1));
			}
			return base.GenerateAndSpawn(rect, map, parms, layoutDef);
		}
    }
}
