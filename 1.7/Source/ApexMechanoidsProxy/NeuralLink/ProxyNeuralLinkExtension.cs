using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.NeuralLink
{
    public class ProxyNeuralLinkExtension : DefModExtension
    {
        public float commandRange = 24.9f;

        public float farFactor = 0.5f;

        public float offMapFactor = 0.5f;

        public float extraProxyFactor = 0.8f;

        public int levelWithoutMaster = 3;

        public int combatLevelWithoutMaster = 5;

        public int refreshTicks = 60;

        public int LevelWithoutMaster(SkillDef skill)
        {
            return skill == SkillDefOf.Shooting || skill == SkillDefOf.Melee ? combatLevelWithoutMaster : levelWithoutMaster;
        }
    }
}
