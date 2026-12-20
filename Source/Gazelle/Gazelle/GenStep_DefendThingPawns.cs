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

            int seed = OutpostSitePartUtility.GetPawnGroupMakerSeed(sitePart.parms);
            var groupParms = GroupMakerParms(map.Tile, faction, sitePart.parms.threatPoints, seed);

            var spawned = new List<Pawn>();
            foreach (var pawn in PawnGroupMakerUtility.GeneratePawns(groupParms))
            {
                if (TryFindSpawnCell(map, center, out IntVec3 cell))
                {
                    GenSpawn.Spawn(pawn, cell, map);
                    spawned.Add(pawn);
                }
                else
                {
                    // Same as vanilla PawnGenerator for pawns it cannot use.
                    Find.WorldPawns.PassToWorld(pawn, PawnDiscardDecideMode.Discard);
                }
            }

            if (spawned.Count == 0)
                return;

            LordMaker.MakeNewLord(faction, new LordJob_DefendPoint(center, wanderRadius, defendRadius), map, spawned);

            if (!letterLabel.NullOrEmpty())
                Find.LetterStack.ReceiveLetter(letterLabel, letterText, LetterDefOf.ThreatSmall, new LookTargets(spawned));
        }

        // Near the defended thing first, then a wider ring before giving up.
        private bool TryFindSpawnCell(Map map, IntVec3 center, out IntVec3 cell)
        {
            return CellFinder.TryFindRandomCellNear(center, map, spawnRadius, c => c.Standable(map), out cell)
                || CellFinder.TryFindRandomCellNear(center, map, spawnRadius * 3, c => c.Standable(map), out cell);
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
