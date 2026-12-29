using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using Verse;

namespace ApexMechanoidsProxy.Quests
{
    public class QuestNode_Root_MechanoidDestroyer : QuestNode_Root_Site
    {
        protected override bool TestRunInt(Slate slate)
        {
            if (Faction.OfMechanoids == null)
            {
                return false;
            }
            return base.TestRunInt(slate);
        }

        protected override void RunInt()
        {
            Slate slate = QuestGen.slate;
            Quest quest = QuestGen.quest;
            Faction faction = Faction.OfMechanoids;
            if (faction == null)
            {
                Log.Error("Could not find mechanoid faction.");
                return;
            }
            if (!TryFindSiteTile(slate, out var tile))
            {
                Log.Error("Could not find valid site tile for mechanoid destroyer quest.");
                return;
            }
            string text = QuestGenUtility.HardcodedSignalWithQuestID("site.MapGenerated");
            string inSignal = QuestGenUtility.HardcodedSignalWithQuestID("site.MapRemoved");
            Site site = QuestGen_Sites.GenerateSite(new SitePartDefWithParams[1]
            {
                new SitePartDefWithParams(APMP_DefOf.APMP_Site_MechanoidDestroyer, new SitePartParams
                {
                    points = slate.Get("points", 0f),
                    threatPoints = slate.Get("points", 0f)
                })
            }, tile, faction, hiddenSitePartsPossible: false, null, WorldObjectDefOf.Site);
            slate.Set("site", site);
            quest.SpawnWorldObject(site);
            QuestPart_Choice.Choice choice = new QuestPart_Choice.Choice();
            choice.rewards.Add(new Reward_DefinedThingDef(APMP_DefOf.APMP_EchoCore));
            quest.RewardChoice().choices.Add(choice);
            quest.End(QuestEndOutcome.Success, 0, null, text);
            quest.End(QuestEndOutcome.Unknown, 0, null, inSignal);
        }
    }
}
