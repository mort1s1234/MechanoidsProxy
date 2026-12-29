using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Quests
{
    public class GenStep_MechanoidOutpost : GenStep_LargeRuins
    {
		public override int SeedPart => 79884899;
		protected override int RegionSize => 45;
		protected override FloatRange DefaultMapFillPercentRange => new FloatRange(0.6f, 0.75f);
		protected override FloatRange MergeRange => new FloatRange(1f, 1f);
		protected override int MoveRangeLimit => 6;
		protected override int ContractLimit => 6;
		protected override int MinRegionSize => 15;
		protected override IntRange RuinsMinMaxRange => new IntRange(2, 6);
		protected override LayoutDef LayoutDef => APMP_DefOf.APMP_MechanoidOutpost;
		protected override Faction Faction => Faction.OfMechanoids;
    }
}
