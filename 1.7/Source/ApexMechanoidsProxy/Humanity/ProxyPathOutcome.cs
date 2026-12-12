using System.Collections.Generic;
using RimWorld;

namespace ApexMechanoidsProxy.Humanity
{
    public class ProxyPathOutcome
    {
        public ProxyPath path;

        public List<AbilityDef> grantAbilities = new List<AbilityDef>();

        public List<AbilityDef> removeAbilities = new List<AbilityDef>();

        public float commandRange;

        public float relayRange;

        public float relayRangeOffMap;

        public float malfunctionMtbDays;

        public float coldPresenceRadius;

        public float panicMtbHours;

        public float panicSearchRadius = 20f;

        public float bleakTalkMtbDays;
    }
}
