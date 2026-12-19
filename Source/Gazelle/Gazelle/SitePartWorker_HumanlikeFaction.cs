using RimWorld;

namespace Gazelle
{
    public class SitePartWorker_HumanlikeFaction : SitePartWorker
    {
        public override bool FactionCanOwn(Faction faction)
        {
            return faction != null && faction.def.humanlikeFaction;
        }
    }
}
