using System.Collections.Generic;
using ApexMechanoidsProxy.Humanity;
using ApexMechanoidsProxy.Unit;
using RimWorld;
using UnityEngine;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink
{
    public static class NeuralLinkUtility
    {
        private static readonly ProxyNeuralLinkExtension DefaultSettings = new ProxyNeuralLinkExtension();

        public static ProxyNeuralLinkExtension Settings(Pawn proxy)
        {
            return proxy.def.GetModExtension<ProxyNeuralLinkExtension>() ?? DefaultSettings;
        }

        public static int CopiedLevel(SkillRecord proxySkill, bool includeAptitudes)
        {
            Pawn proxy = proxySkill.Pawn;
            int baseLevel = Settings(proxy).LevelWithoutMaster(proxySkill.def);
            CompProxy link = proxy.GetComp<CompProxy>();
            Pawn master = link?.Master;
            if (master?.skills == null)
            {
                return baseLevel;
            }
            int masterLevel = master.skills.GetSkill(proxySkill.def).GetLevel(includeAptitudes);
            int copied = Mathf.RoundToInt(masterLevel * link.LinkFactor);
            return Mathf.Clamp(Mathf.Max(baseLevel, copied), 0, SkillRecord.MaxLevel);
        }

        public static bool MasterOnSameMap(Pawn proxy)
        {
            Pawn master = proxy.GetOverseer();
            return master != null && master.MapHeld != null && master.MapHeld == proxy.MapHeld;
        }

        public static string LinkInspectLine(Pawn proxy)
        {
            Pawn master = proxy.GetOverseer();
            if (master == null)
            {
                return "APMP_LinkNoMaster".Translate().Resolve();
            }
            string factor = ComputeFactor(proxy, master).ToStringPercent();
            if (!MasterOnSameMap(proxy))
            {
                return "APMP_LinkMasterAway".Translate(factor.Named("FACTOR"), master.Named("MASTER")).Resolve();
            }
            int distance = Mathf.RoundToInt(master.PositionHeld.DistanceTo(proxy.PositionHeld));
            return "APMP_LinkMasterNear".Translate(factor.Named("FACTOR"), master.Named("MASTER"), distance.Named("DISTANCE")).Resolve();
        }

        public static float ComputeFactor(Pawn proxy, Pawn master)
        {
            return DistanceFactor(proxy, master) * InterferenceFactor(proxy, ProxyCount(master));
        }

        public static int ProxyCount(Pawn master)
        {
            if (master?.mechanitor == null)
            {
                return 0;
            }
            List<Pawn> overseen = master.mechanitor.OverseenPawns;
            int livingProxies = 0;
            for (int proxyIndex = 0; proxyIndex < overseen.Count; proxyIndex++)
            {
                if (overseen[proxyIndex].IsProxy() && !overseen[proxyIndex].Dead)
                {
                    livingProxies++;
                }
            }
            return livingProxies;
        }

        private static float InterferenceFactor(Pawn proxy, int proxyCount)
        {
            return proxyCount <= 1 ? 1f : Mathf.Pow(Settings(proxy).extraProxyFactor, proxyCount - 1);
        }

        private static float DistanceFactor(Pawn proxy, Pawn master)
        {
            ProxyNeuralLinkExtension settings = Settings(proxy);
            if (master.MapHeld == null || master.MapHeld != proxy.MapHeld)
            {
                return settings.offMapFactor;
            }
            if (master.Spawned && master.mechanitor != null && master.mechanitor.CanCommandTo(proxy.PositionHeld))
            {
                return 1f;
            }
            float distance = master.PositionHeld.DistanceTo(proxy.PositionHeld);
            float range = Mathf.Max(settings.commandRange, ProxyPathUtility.CommandRangeOf(master));
            float beyond = Mathf.Clamp01((distance - range) / range);
            return Mathf.Lerp(1f, settings.farFactor, beyond);
        }
    }
}
