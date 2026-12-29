using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace ApexMechanoidsProxy.Quests
{
    public class QuestNode_Root_CrashedSpecialTransport : QuestNode
    {
        private const int QuestStartDelay = 120;
	    private static IntRange RaidDelayTicksRange = new IntRange(18000, 30000);
	    private static IntRange RaidIntervalTicksRange = new IntRange(17500, 22500);
	    private static float MinRaidThreatPointsFactor = 0.3f;
	    private static float MaxRaidThreatPointsFactor = 0.55f;
	    private static int SpacedroneDestroyDelayTicks = 1800000;

	    protected override void RunInt()
	    {
			if (!ModLister.CheckRoyalty("Crashed special transport"))
			{
				return;
			}
	    	Quest quest = QuestGen.quest;
	    	Slate slate = QuestGen.slate;
	    	Map map = QuestGen_Get.GetMap();
	    	float num = slate.Get("points", 0f);
	    	bool allowViolentQuests = Find.Storyteller.difficulty.allowViolentQuests;
	    	QuestPart_SpawnSpaceDrone.TryFindSpacedronePosition(map, out var landingSpot);
	    	Thing spacedrone = ThingMaker.MakeThing(APMP_DefOf.APMP_CrashedSpecialTransport);
	    	string text = QuestGen.GenerateNewSignal("RaidsDelay");
	    	string spacedroneDestroyedSignal = QuestGenUtility.HardcodedSignalWithQuestID("spacedrone.Destroyed");
	    	string spacedroneHackedSignal = QuestGenUtility.HardcodedSignalWithQuestID("spacedrone.Hacked");
	    	string triggerRaidSignal = QuestGen.GenerateNewSignal("TriggerRaid");
	    	string text2 = QuestGen.GenerateNewSignal("QuestEndSuccess");
	    	string text3 = QuestGen.GenerateNewSignal("QuestEndFailure");
	    	string text4 = QuestGen.GenerateNewSignal("SpacedroneDelayDestroy");
	    	quest.Delay(QuestStartDelay, delegate
	    	{
	    		quest.Letter(LetterDefOf.NeutralEvent, null, null, null, null, useColonistsFromCaravanArg: false, QuestPart.SignalListenMode.OngoingOnly, label: "LetterLabelSpacedroneIncoming".Translate(), text: "LetterTextSpacedroneIncoming".Translate(), lookTargets: Gen.YieldSingle(spacedrone));
	    		quest.SpawnSpaceDrone(map, ThingDefOf.ShuttleCrashing, Gen.YieldSingle(spacedrone), null, landingSpot);
	    	}, null, null, null, reactivatable: false, null, null, isQuestTimeout: false, null, null, null, tickHistorically: false, QuestPart.SignalListenMode.OngoingOnly, waitUntilPlayerHasHomeMap: true);
	    	if (allowViolentQuests)
	    	{
	    		TryFindEnemyFaction(out var enemyFaction);
                QuestPart_FactionGoodwillLocked questPart_FactionGoodwillLocked = new QuestPart_FactionGoodwillLocked
                {
                    faction1 = Faction.OfPlayer,
                    faction2 = enemyFaction,
                    inSignalEnable = QuestGen.slate.Get<string>("inSignal")
                };
                quest.AddPart(questPart_FactionGoodwillLocked);
                QuestPart_Delay questPart_Delay = new QuestPart_Delay
                {
                    delayTicks = RaidDelayTicksRange.RandomInRange,
                    alertLabel = "QuestPartRaidsDelay".Translate(),
                    alertExplanation = "QuestPartRaidsDelayDesc".Translate(),
                    ticksLeftAlertCritical = 60000,
                    inSignalEnable = QuestGen.slate.Get<string>("inSignal")
                };
                questPart_Delay.alertCulprits.Add(spacedrone);
	    		questPart_Delay.isBad = true;
	    		questPart_Delay.outSignalsCompleted.Add(text);
	    		questPart_Delay.waitUntilPlayerHasHomeMap = true;
	    		quest.AddPart(questPart_Delay);
	    		quest.Signal(text, delegate
	    		{
	    			QuestPart_PassOutInterval part = new QuestPart_PassOutInterval
	    			{
	    				inSignalEnable = QuestGen.slate.Get<string>("inSignal"),
	    				outSignals = { triggerRaidSignal },
	    				inSignalsDisable = { spacedroneHackedSignal, spacedroneDestroyedSignal },
	    				ticksInterval = RaidIntervalTicksRange
	    			};
	    			quest.AddPart(part);
	    		});
                QuestPart_RandomRaid questPart_RandomRaid = new QuestPart_RandomRaid
                {
                    inSignal = triggerRaidSignal,
                    mapParent = map.Parent,
                    pointsRange = new FloatRange(num * MinRaidThreatPointsFactor, num * MaxRaidThreatPointsFactor),
                    faction = enemyFaction,
                    arrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn,
                    raidStrategy = RaidStrategyDefOf.ImmediateAttack,
                    attackTargets = new List<Thing> { spacedrone },
                    generateFightersOnly = true,
                    customLetterLabel = "Raid".Translate() + ": " + enemyFaction.Name,
                    customLetterText = "LetterTextRaidSpacedrone".Translate(enemyFaction.NameColored, spacedrone.LabelCap).Resolve(),
                    fallbackToPlayerHomeMap = true
                };
                quest.AddPart(questPart_RandomRaid);
	    		slate.Set("enemyFaction", enemyFaction);
	    		slate.Set("enemyFactionNeolithic", enemyFaction.def.techLevel == TechLevel.Neolithic);
	    	}
	    	Quest quest2 = quest;
	    	int spacedroneDestroyDelayTicks = SpacedroneDestroyDelayTicks;
            void inner()
            {
            }
            string expiryInfoPart = "SpacedroneSelfDestructsIn".Translate();
	    	quest2.Delay(spacedroneDestroyDelayTicks, inner, null, null, text4, reactivatable: false, null, null, isQuestTimeout: false, expiryInfoPart);
	    	quest.AnySignal(new string[2] { text4, spacedroneHackedSignal }, delegate
	    	{
	    		quest.StartWick(spacedrone);
	    	});
	    	QuestPart_Filter_AllThingsHacked questPart_Filter_AllThingsHacked = new QuestPart_Filter_AllThingsHacked();
	    	questPart_Filter_AllThingsHacked.things.Add(spacedrone);
	    	questPart_Filter_AllThingsHacked.inSignal = spacedroneDestroyedSignal;
	    	questPart_Filter_AllThingsHacked.outSignal = text2;
	    	questPart_Filter_AllThingsHacked.outSignalElse = text3;
	    	quest.AddPart(questPart_Filter_AllThingsHacked);
            QuestPart_Choice.Choice choice = new QuestPart_Choice.Choice();
            choice.rewards.Add(new Reward_DefinedThingDef(APMP_DefOf.APMP_EchoCore));
            quest.RewardChoice().choices.Add(choice);
	    	quest.End(QuestEndOutcome.Fail, 0, null, text3, QuestPart.SignalListenMode.OngoingOnly, sendStandardLetter: true);
	    	quest.End(QuestEndOutcome.Success, 0, null, text2, QuestPart.SignalListenMode.OngoingOnly, sendStandardLetter: true);
	    	quest.End(QuestEndOutcome.Fail, 0, null, QuestGenUtility.HardcodedSignalWithQuestID("map.MapRemoved"));
	    	slate.Set("map", map);
	    	slate.Set("spacedrone", spacedrone);
	    	slate.Set("raidIntervalAvg", RaidIntervalTicksRange.Average);
	    	slate.Set("allowViolence", allowViolentQuests);
	    	slate.Set("destroyDelayTicks", SpacedroneDestroyDelayTicks);
	    }

	    protected override bool TestRunInt(Slate slate)
	    {
	    	if (Find.Storyteller.difficulty.allowViolentQuests && !TryFindEnemyFaction(out var _))
	    	{
	    		return false;
	    	}
	    	Map map = QuestGen_Get.GetMap();
            if (map != null)
            {
                return QuestPart_SpawnSpaceDrone.TryFindSpacedronePosition(map, out IntVec3 spot);
            }
            return false;
	    }

	    private bool CanUseFaction(Faction f)
	    {
	    	if (!f.temporary && !f.defeated && !f.IsPlayer && (f.def.humanlikeFaction || f == Faction.OfMechanoids) && (!f.Hidden || f == Faction.OfMechanoids))
	    	{
	    		return f.HostileTo(Faction.OfPlayer);
	    	}
	    	return false;
	    }

	    private bool TryFindEnemyFaction(out Faction enemyFaction)
	    {
	    	return Find.FactionManager.AllFactions.Where(CanUseFaction).TryRandomElement(out enemyFaction);
	    }
    }
}
