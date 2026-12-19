using RimWorld;
using UnityEngine;
using Verse;

namespace Gazelle
{
    public class GenStep_PlaceThingsNear : GenStep
    {
        public ThingDef nearThing;
        public int radius = 8;
        public List<ThingPlacement> things = [];

        public override int SeedPart => 418230671;

        public override void Generate(Map map, GenStepParams parms)
        {
            var center = MapThingUtility.PositionOfFirstOrCenter(map, nearThing);

            foreach (var entry in things)
            {
                // Missing when the def comes from a mod that is not loaded.
                if (entry.thing == null)
                    continue;

                var stacks = entry.stacks.RandomInRange;
                for (var i = 0; i < stacks; i++)
                {
                    var thing = ThingMaker.MakeThing(entry.thing, GenStuff.DefaultStuffFor(entry.thing));
                    thing.stackCount = Mathf.Clamp(entry.stackSize.RandomInRange, 1, entry.thing.stackLimit);
                    GenPlace.TryPlaceThing(thing, FindCell(map, center), map, ThingPlaceMode.Near);
                }
            }
        }

        private IntVec3 FindCell(Map map, IntVec3 center)
        {
            if (CellFinder.TryFindRandomCellNear(center, map, radius, c => c.Standable(map) && c.GetFirstItem(map) == null, out IntVec3 cell))
                return cell;

            return center;
        }
    }

    public class ThingPlacement
    {
        public ThingDef thing;

        public IntRange stacks = IntRange.One;

        public IntRange stackSize = IntRange.One;
    }
}
