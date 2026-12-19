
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
    }
}
