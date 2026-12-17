using System;
using System.Collections.Generic;
using ApexMechanoidsProxy.ModCompat;
using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public static class ProxyUsables
    {
        public static readonly List<Type> MechanitorEffects = BuildMechanitorEffects();

        public static bool CountsAsFleshUser(Pawn user, CompUsable usable)
        {
            return user.RaceProps.IsFlesh || (user.IsProxy() && OffersMechanitorEffect(usable.parent));
        }

        public static bool OffersMechanitorEffect(Thing thing)
        {
            if (!(thing is ThingWithComps withComps))
            {
                return false;
            }
            foreach (ThingComp comp in withComps.AllComps)
            {
                if (comp is CompUseEffect && MechanitorEffects.Contains(comp.GetType()))
                {
                    return true;
                }
            }
            return false;
        }

        private static List<Type> BuildMechanitorEffects()
        {
            List<Type> effects = new List<Type> { typeof(CompUseEffect_CallBossgroup) };
            Type apexEffect = ApexMechanoidsCompat.CallMulBossgroupEffect();
            if (apexEffect != null)
            {
                effects.Add(apexEffect);
            }
            return effects;
        }
    }
}
