using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public static class ProxyTrackers
    {
        public static void EnsureBioTrackers(Pawn proxy)
        {
            if (proxy.story == null)
            {
                proxy.story = new Pawn_StoryTracker(proxy);
            }
            if (proxy.skills == null)
            {
                proxy.skills = new Pawn_SkillTracker(proxy);
                SetFixedLevels(proxy);
            }
        }

        private static void SetFixedLevels(Pawn proxy)
        {
            int fixedLevel = proxy.RaceProps.mechFixedSkillLevel;
            foreach (SkillRecord skill in proxy.skills.skills)
            {
                skill.Level = fixedLevel;
                skill.passion = Passion.None;
            }
        }
    }
}
