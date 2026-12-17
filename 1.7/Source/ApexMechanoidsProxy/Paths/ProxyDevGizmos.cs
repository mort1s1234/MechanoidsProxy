using System.Collections.Generic;
using ApexMechanoidsProxy.Humanity;
using ApexMechanoidsProxy.Story;
using Verse;

namespace ApexMechanoidsProxy.Paths
{
    public static class ProxyDevGizmos
    {
        private const int HumanityStep = 10;

        public static IEnumerable<Gizmo> For(CompProxyHumanity humanity, Pawn proxy)
        {
            string value = "Humanity in the RimNovel story: " + ProxyStory.HumanityOf(proxy);
            yield return Dev("DEV: Humanity +10", value, () => ProxyStory.ChangeHumanity(proxy, HumanityStep));
            yield return Dev("DEV: Humanity -10", value, () => ProxyStory.ChangeHumanity(proxy, -HumanityStep));
            yield return Dev("DEV: Reset humanity", value, () => ProxyStory.ResetHumanity(proxy));
            if (!humanity.PathChosen)
            {
                yield return Dev("DEV: Choose path by humanity", value, humanity.ChoosePathByHumanity);
                yield break;
            }
            yield return Dev("DEV: Reset path", humanity.ResetPath);
            ProxyPathOutcome outcome = humanity.ChosenOutcome;
            if (outcome == null)
            {
                yield break;
            }
            if (outcome.malfunctionMtbDays > 0f)
            {
                yield return Dev("DEV: Hive malfunction now", () => PathDrawbacks.StartHiveMalfunction(proxy));
            }
            if (outcome.panicMtbHours > 0f)
            {
                yield return Dev("DEV: Ark panic now", () => PathDrawbacks.PanicShelter(proxy, proxy.Map, outcome.panicSearchRadius));
            }
            if (outcome.bleakTalkMtbDays > 0f)
            {
                yield return Dev("DEV: Bleak talk now", () => PathDrawbacks.BleakTalk(proxy, proxy.Map));
            }
        }

        private static Command_Action Dev(string label, System.Action action)
        {
            return Dev(label, null, action);
        }

        private static Command_Action Dev(string label, string description, System.Action action)
        {
            return new Command_Action
            {
                defaultLabel = label,
                defaultDesc = description,
                action = action
            };
        }
    }
}
