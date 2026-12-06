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
            CompProxy link = proxy.GetComp<CompProxy>();
            Pawn master = link?.Master;
            if (master?.skills == null)
            {
                return Settings(proxy).levelWithoutMaster;
            }
            int masterLevel = master.skills.GetSkill(proxySkill.def).GetLevel(includeAptitudes);
            return Mathf.Clamp(Mathf.RoundToInt(masterLevel * link.LinkFactor), 0, SkillRecord.MaxLevel);
        }

        public static float ComputeFactor(Pawn proxy, Pawn master)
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
            float beyond = Mathf.Clamp01((distance - settings.commandRange) / settings.commandRange);
            return Mathf.Lerp(1f, settings.farFactor, beyond);
        }
    }
}
