using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace Gazelle
{
    // Same flow as vanilla GenStep_SitePawns, but the faction defends site
    public class GenStep_DefendThingPawns : GenStep
    {
        public ThingDef defendThing;
        public PawnGroupKindDef pawnGroupKindDef;
        public int spawnRadius = 10;

        public float? defendRadius;
        public float? wanderRadius;

        [MustTranslate]
        public string letterLabel;

        [MustTranslate]
        public string letterText;

        public override int SeedPart => 730561894;

        public override void Generate(Map map, GenStepParams parms)
        {
            var sitePart = parms.sitePart;
            var faction = sitePart?.site?.Faction;
            if (faction == null)
                return;

            var center = MapThingUtility.PositionOfFirstOrCenter(map, defendThing);
            var lord = LordMaker.MakeNewLord(faction, new LordJob_DefendPoint(center, wanderRadius, defendRadius), map);

            int seed = OutpostSitePartUtility.GetPawnGroupMakerSeed(sitePart.parms);
            var groupParms = GroupMakerParms(map.Tile, faction, sitePart.parms.threatPoints, seed);

            var lookTargets = new LookTargets();
            foreach (var pawn in PawnGroupMakerUtility.GeneratePawns(groupParms))
            {
                if (CellFinder.TryFindRandomCellNear(center, map, spawnRadius, c => c.Standable(map), out IntVec3 cell))
                {
                    GenSpawn.Spawn(pawn, cell, map);
                    lord.AddPawn(pawn);
                    lookTargets.targets.Add(pawn);
                }
            }

            if (lookTargets.Any && !letterLabel.NullOrEmpty())
                Find.LetterStack.ReceiveLetter(letterLabel, letterText, LetterDefOf.ThreatSmall, lookTargets);
        }

        private PawnGroupMakerParms GroupMakerParms(PlanetTile tile, Faction faction, float points, int seed)
        {
            // Same fallback as vanilla when the faction has no group maker of the wanted kind.
            var groupKind = pawnGroupKindDef;
            if (groupKind == null || !faction.def.pawnGroupMakers.Any(maker => maker.kindDef == groupKind))
                groupKind = PawnGroupKindDefOf.Settlement;

            var groupParms = new PawnGroupMakerParms
            {
                groupKind = groupKind,
                tile = tile,
                faction = faction,
                inhabitants = true,
                generateFightersOnly = true,
                seed = seed
            };
            groupParms.points = Mathf.Max(points, faction.def.MinPointsToGeneratePawnGroup(groupKind, groupParms));
            return groupParms;
        }
    }
}
