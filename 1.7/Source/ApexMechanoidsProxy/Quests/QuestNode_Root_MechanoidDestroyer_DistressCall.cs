using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using Verse;

namespace ApexMechanoidsProxy.Quests
{
    public class QuestNode_Root_MechanoidDestroyer_DistressCall : QuestNode
    {
        private static List<LandmarkDef> allowedLandmarksCached;
    	private const string SitePartTag = "APMP_Site_MechanoidDestroyer_DistressCall";
    	private const int MaxDistanceFromColony = 9;
    	private const int MinDistanceFromColony = 3;
    	private const float MinPoints = 100f;
    	private const int TimeoutTicks = 900000;
    	private const float EmpireSitePointsThreshold = 2000f;

    	protected static List<LandmarkDef> AllowedLandmarks
    	{
    		get
    		{
    			if (ModsConfig.OdysseyActive && allowedLandmarksCached == null)
    			{
    				allowedLandmarksCached = new List<LandmarkDef>
    				{
    					LandmarkDefOf.Oasis,
    					LandmarkDefOf.Lake,
    					LandmarkDefOf.LakeWithIsland,
    					LandmarkDefOf.LakeWithIslands,
    					LandmarkDefOf.Pond,
    					LandmarkDefOf.DryLake,
    					LandmarkDefOf.ToxicLake,
    					LandmarkDefOf.Wetland,
    					LandmarkDefOf.HotSprings,
    					LandmarkDefOf.CoastalIsland,
    					LandmarkDefOf.Peninsula,
    					LandmarkDefOf.Valley,
    					LandmarkDefOf.Cavern,
    					LandmarkDefOf.Chasm,
    					LandmarkDefOf.Cliffs,
    					LandmarkDefOf.Hollow,
    					LandmarkDefOf.TerraformingScar,
    					LandmarkDefOf.Dunes
    				};
    			}
    			return allowedLandmarksCached;
    		}
    	}

    	protected override bool TestRunInt(Slate slate)
    	{
    		if (!Find.Storyteller.difficulty.allowViolentQuests)
    		{
    			return false;
    		}
    		QuestGenUtility.TestRunAdjustPointsForDistantFight(slate);
    		float num = slate.Get("points", 0f);
    		if (num < MinPoints)
    		{
    			return false;
    		}
            if (TryFindSiteTile(out var _, exitOnFirstTileFound: true))
            {
                return TryFindFaction(num, out Faction faction);
            }
            return false;
    	}

    	protected override void RunInt()
    	{
    		Quest quest = QuestGen.quest;
    		Slate slate = QuestGen.slate;
    		float num = slate.Get("points", 0f);
    		if (num < MinPoints)
    		{
    			num = MinPoints;
    		}
    		TryFindSiteTile(out var tile);
    		TryFindFaction(num, out var faction);
    		slate.Set("faction", faction);
    		IEnumerable<SitePartDef> source = DefDatabase<SitePartDef>.AllDefs.Where(def => def.tags != null && def.tags.Contains(SitePartTag) && typeof(SitePartWorker_DistressCall).IsAssignableFrom(def.workerClass));
    		Site site = QuestGen_Sites.GenerateSite(new SitePartDefWithParams[1]
    		{
    			new SitePartDefWithParams(source.RandomElementByWeight(sp => sp.selectionWeight), new SitePartParams
    			{
    				threatPoints = num
    			})
    		}, tile, faction);
    		quest.SpawnWorldObject(site);
    		slate.Set("site", site);
    		string inSignalEnable = QuestGenUtility.HardcodedSignalWithQuestID("site.MapGenerated");
    		string inSignal = QuestGenUtility.HardcodedSignalWithQuestID("site.NoActiveThreats");
    		string inSignal2 = QuestGenUtility.HardcodedSignalWithQuestID("site.MapRemoved");
    		quest.Letter(LetterDefOf.NeutralEvent, null, null, label: "DistressSignalLabel".Translate(), text: "DistressSignalText".Translate(site.Faction.Named("FACTION")).Resolve(), lookTargets: Gen.YieldSingle(site), relatedFaction: site.Faction);
    		QuestPart_Choice questPart_Choice = quest.RewardChoice();
    		QuestPart_Choice.Choice item = new QuestPart_Choice.Choice
    		{
    			rewards = { new Reward_CampLoot() }
    		};
    		questPart_Choice.choices.Add(item);
    		quest.WorldObjectTimeout(site, TimeoutTicks);
    		quest.Delay(TimeoutTicks, delegate
    		{
    			QuestGen_End.End(quest, QuestEndOutcome.Fail);
    		});
    		quest.End(QuestEndOutcome.Success, 0, null, inSignal);
    		quest.End(QuestEndOutcome.Fail, 0, null, inSignal2);
    	}

    	private bool TryFindFaction(float points, out Faction faction)
    	{
    		return Find.FactionManager.AllFactionsListForReading.Where(f => FactionUsable(f, points)).TryRandomElement(out faction);
    	}

    	private bool FactionUsable(Faction f, float points)
    	{
    		if (ModsConfig.RoyaltyActive && points < EmpireSitePointsThreshold && f == Faction.OfEmpire)
    		{
    			return false;
    		}
    		if (!f.def.canGenerateQuestSites)
    		{
    			return false;
    		}
    		if (f.def.humanlikeFaction && !f.def.pawnGroupMakers.NullOrEmpty())
    		{
    			return !f.def.permanentEnemy;
    		}
    		return false;
    	}

    	private bool TryFindSiteTile(out PlanetTile tile, bool exitOnFirstTileFound = false)
    	{
    		return TileFinder.TryFindNewSiteTile(out tile, MinDistanceFromColony, MaxDistanceFromColony, allowCaravans: false, AllowedLandmarks, 0.5f, canSelectComboLandmarks: true, TileFinderMode.Near, exitOnFirstTileFound);
    	}
    }
}
