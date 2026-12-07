using System.Collections.Generic;
using ApexMechanoidsProxy.Humanity;
using Verse;

namespace ApexMechanoidsProxy.Paths
{
    public static class ProxyDevGizmos
    {
        private const int HumanityStep = 10;

        public static IEnumerable<Gizmo> For(CompProxyHumanity humanity, Pawn proxy)
        {
            yield return Dev("DEV: Humanity +10", () => humanity.Change(HumanityStep));
            yield return Dev("DEV: Humanity -10", () => humanity.Change(-HumanityStep));
            if (!humanity.PathChosen)
            {
                yield return Dev("DEV: Choose path by scale", humanity.ChoosePathByScale);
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
            return new Command_Action
            {
                defaultLabel = label,
                action = action
            };
        }
    }
}
