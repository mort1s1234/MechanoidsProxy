using RimWorld;
using Verse;

namespace ApexMechanoidsProxy.Abilities
{
    public class CompAbilityEffect_Ark : CompAbilityEffect
    {
        private CompProxyArk Ark => parent.pawn.GetComp<CompProxyArk>();

        public override bool GizmoDisabled(out string reason)
        {
            if (Ark == null)
            {
                reason = "APMP_ArkNoChassis".Translate();
                return true;
            }
            if (Ark.Sheltered != null)
            {
                reason = "APMP_ArkFull".Translate(Ark.Sheltered.Named("PAWN"));
                return true;
            }
            reason = null;
            return false;
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            AcceptanceReport report = CanShelter(target.Pawn);
            if (!report.Accepted && throwMessages && !report.Reason.NullOrEmpty())
            {
                Messages.Message(report.Reason, parent.pawn, MessageTypeDefOf.RejectInput, false);
            }
            return report.Accepted && base.Valid(target, throwMessages);
        }

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Pawn pawn = target.Pawn;
            if (CanShelter(pawn).Accepted)
            {
                Ark.Shelter(pawn);
            }
        }

        private AcceptanceReport CanShelter(Pawn pawn)
        {
            if (pawn == null || pawn == parent.pawn || !pawn.RaceProps.Humanlike)
            {
                return "APMP_ArkOnlyPeople".Translate();
            }
            if (pawn.Faction != parent.pawn.Faction)
            {
                return "APMP_ArkOnlyFriendly".Translate();
            }
            if (pawn == parent.pawn.GetOverseer())
            {
                return "APMP_ArkNotMaster".Translate(pawn.Named("MASTER"));
            }
            if (Ark == null || Ark.Sheltered != null)
            {
                return false;
            }
            return true;
        }
    }
}
