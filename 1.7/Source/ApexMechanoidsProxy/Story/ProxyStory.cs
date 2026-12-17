using ApexMechanoidsProxy.Humanity;
using RimNovelFramework;
using UnityEngine;
using Verse;

namespace ApexMechanoidsProxy.Story
{
    public static class ProxyStory
    {
        private const string PathFlagPrefix = "APMP_PathChosen_";

        private static readonly ProxyPath[] Paths = { ProxyPath.Hive, ProxyPath.Symbiosis, ProxyPath.Humanity };

        private static WorldComponent_NovelTracker Tracker => Find.World?.GetComponent<WorldComponent_NovelTracker>();

        public static int HumanityOf(Pawn proxy)
        {
            return Mathf.RoundToInt(Tracker?.GetAlignment(proxy) ?? 0f);
        }

        public static ProxyPath PathByHumanity(Pawn proxy)
        {
            switch (Tracker?.GetAlignmentTier(proxy))
            {
                case AlignmentTier.Low:
                    return ProxyPath.Hive;
                case AlignmentTier.High:
                    return ProxyPath.Humanity;
                default:
                    return ProxyPath.Symbiosis;
            }
        }

        public static void ChangeHumanity(Pawn proxy, int delta)
        {
            Tracker?.ModifyAlignment(proxy, delta);
        }

        public static void ResetHumanity(Pawn proxy)
        {
            WorldComponent_NovelTracker tracker = Tracker;
            NovelStoryDef story = tracker?.FindStoryDef(proxy);
            if (story != null)
            {
                tracker.ModifyAlignment(proxy, story.initialAlignment - tracker.GetAlignment(proxy));
            }
        }

        public static bool TryGetPathChosenInStory(Pawn proxy, out ProxyPath path)
        {
            WorldComponent_NovelTracker tracker = Tracker;
            foreach (ProxyPath candidate in Paths)
            {
                if (tracker != null && tracker.HasDialogueFlag(proxy, PathFlagPrefix + candidate))
                {
                    path = candidate;
                    return true;
                }
            }
            path = ProxyPath.Symbiosis;
            return false;
        }

        public static void ClearPathFlags(Pawn proxy)
        {
            WorldComponent_NovelTracker tracker = Tracker;
            foreach (ProxyPath path in Paths)
            {
                tracker?.ClearDialogueFlag(proxy, PathFlagPrefix + path);
            }
        }
    }
}
