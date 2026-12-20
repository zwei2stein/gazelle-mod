
using Verse;

namespace Gazelle
{
    public static class MapThingUtility
    {
        public static IntVec3 PositionOfFirstOrCenter(Map map, ThingDef def)
        {
            if (def != null)
            {
                var things = map.listerThings.ThingsOfDef(def);
                if (things.Count > 0)
                    return things[0].Position;
            }

            return map.Center;
        }

        // Random standable for pawn with fallback
        public static IntVec3 FreeItemCellNear(Map map, IntVec3 center, int radius)
        {
            if (CellFinder.TryFindRandomCellNear(center, map, radius, c => c.Standable(map) && c.GetFirstItem(map) == null, out IntVec3 cell))
                return cell;

            return center;
        }
    }
}
