using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public static class ProxyTrackers
    {
        public static void EnsureBioTrackers(Pawn proxy)
        {
            // A story tracker shows the Bio tab, and its character card reads pawn.Name without a null check.
            if (proxy.Name == null)
            {
                proxy.Name = new NameSingle(proxy.KindLabel.CapitalizeFirst());
            }
            if (proxy.story == null)
            {
                proxy.story = new Pawn_StoryTracker(proxy);
            }
            if (proxy.story.bodyType == null)
            {
                proxy.story.bodyType = BodyTypeDefOf.Thin;
            }
            if (proxy.skills == null)
            {
                proxy.skills = new Pawn_SkillTracker(proxy);
            }
            if (proxy.interactions == null)
            {
                proxy.interactions = new Pawn_InteractionsTracker(proxy);
            }
        }
    }
}
