using Verse;

namespace ApexMechanoidsProxy.Unit
{
    public class RecipeWorker_GestateProxy : RecipeWorker
    {
        public override bool AvailableOnNow(Thing thing, BodyPartRecord part = null)
        {
            return base.AvailableOnNow(thing, part) && !ProxyLimit.Reached(null);
        }
    }
}
