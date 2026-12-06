using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ApexMechanoidsProxy.Abilities
{
    [StaticConstructorOnStartup]
    public class CompProxyArk : ThingComp, IThingHolder
    {
        private static readonly Texture2D ReleaseIcon = ContentFinder<Texture2D>.Get("UI/Commands/PodEject");

        private ThingOwner<Pawn> innerContainer;

        public CompProxyArk()
        {
            innerContainer = new ThingOwner<Pawn>(this, true, LookMode.Deep, false);
        }

        public Pawn Sheltered => innerContainer.Count > 0 ? innerContainer[0] : null;

        public Pawn Proxy => (Pawn)parent;

        public void GetChildHolders(List<IThingHolder> outChildren)
        {
            ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings());
        }

        public ThingOwner GetDirectlyHeldThings()
        {
            return innerContainer;
        }

        public bool Shelter(Pawn pawn)
        {
            if (Sheltered != null || !pawn.Spawned)
            {
                return false;
            }
            pawn.DeSpawn();
            if (innerContainer.TryAdd(pawn))
            {
                return true;
            }
            GenSpawn.Spawn(pawn, Proxy.PositionHeld, Proxy.MapHeld);
            return false;
        }

        public void Release(Map map)
        {
            Pawn pawn = Sheltered;
            if (pawn == null || map == null)
            {
                return;
            }
            if (!innerContainer.TryDrop(pawn, Proxy.PositionHeld, map, ThingPlaceMode.Near, out Pawn _))
            {
                ProxyLog.Error("could not release " + pawn + " from the ark of " + Proxy);
            }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            Pawn sheltered = Sheltered;
            if (sheltered == null || !Proxy.IsColonyMechPlayerControlled)
            {
                yield break;
            }
            yield return new Command_Action
            {
                defaultLabel = "APMP_ArkRelease".Translate(sheltered.Named("PAWN")),
                defaultDesc = "APMP_ArkReleaseDesc".Translate(sheltered.Named("PAWN")),
                icon = ReleaseIcon,
                action = () => Release(Proxy.MapHeld)
            };
        }

        public override string CompInspectStringExtra()
        {
            Pawn sheltered = Sheltered;
            return sheltered == null ? null : "APMP_ArkSheltering".Translate(sheltered.Named("PAWN")).Resolve();
        }

        public override void Notify_Downed()
        {
            Release(Proxy.MapHeld);
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            Release(prevMap);
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Deep.Look(ref innerContainer, "APMP_arkContainer", this);
        }
    }
}
