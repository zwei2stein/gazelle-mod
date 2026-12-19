using RimWorld;
using UnityEngine;
using Verse;

namespace Gazelle
{
    public class GenStep_SetupThingNear : GenStep
    {
        public ThingDef thingDef;
        public FloatRange hitPointsRange = FloatRange.One;
        public bool setPlayerFaction;

        public override int SeedPart => 284716593;

        public override void Generate(Map map, GenStepParams parms)
        {
            var things = map.listerThings.ThingsOfDef(thingDef);
            if (things.Count == 0)
                return;

            var thing = things[0];

            if (thing.def.useHitPoints)
                thing.HitPoints = Mathf.Clamp(Mathf.RoundToInt(thing.MaxHitPoints * hitPointsRange.RandomInRange), 1, thing.MaxHitPoints);
            
            if (setPlayerFaction)
                thing.SetFaction(Faction.OfPlayer);
        }
    }
}
