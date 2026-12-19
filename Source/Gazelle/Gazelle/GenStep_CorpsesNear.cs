using RimWorld;
using UnityEngine;
using Verse;

namespace Gazelle
{
    public class GenStep_CorpsesNear : GenStep
    {
        public ThingDef nearThing;
        public int radius = 8;
        public IntRange count = IntRange.One;

        public List<PawnKindDef> pawnKinds = [];

        public TechLevel factionTechLevel = TechLevel.Undefined;

        public FloatRange corpseAgeDaysRange = FloatRange.Zero;
        public bool forceNoGear;
        public float biocodeWeaponChance;

        public FloatRange gearHitPointsRange = new(0.05f, 0.15f);

        public override int SeedPart => 562094317;

        public override void Generate(Map map, GenStepParams parms)
        {
            var center = MapThingUtility.PositionOfFirstOrCenter(map, nearThing);

            var corpses = count.RandomInRange;
            for (var i = 0; i < corpses; i++)
            {
                if (!pawnKinds.Where(k => k != null).TryRandomElement(out PawnKindDef kind))
                    return;

                var request = new PawnGenerationRequest(
                    kind,
                    RandomFaction(),
                    tile: map.Tile,
                    canGeneratePawnRelations: false,
                    biocodeWeaponChance: biocodeWeaponChance,
                    forceNoGear: forceNoGear);
                var pawn = PawnGenerator.GeneratePawn(request);

                DecayGear(pawn, gearHitPointsRange);

                pawn.Kill(null);
                var corpse = pawn.Corpse;
                if (corpse == null)
                    continue;

                AgeCorpse(corpse);
                GenPlace.TryPlaceThing(corpse, FindCell(map, center), map, ThingPlaceMode.Near);
            }
        }

        private Faction RandomFaction()
        {
            if (factionTechLevel == TechLevel.Undefined)
                return null;

            if (Find.FactionManager.AllFactionsListForReading
                .Where(f => !f.IsPlayer && !f.temporary && !f.defeated && f.def.humanlikeFaction && f.def.techLevel == factionTechLevel)
                .TryRandomElement(out Faction faction))
                return faction;

            return null;
        }

        private void AgeCorpse(Corpse corpse)
        {
            var ageTicks = Mathf.RoundToInt(corpseAgeDaysRange.RandomInRange * GenDate.TicksPerDay);
            if (ageTicks <= 0)
                return;

            corpse.timeOfDeath = Find.TickManager.TicksGame - ageTicks;
            var rottable = corpse.TryGetComp<CompRottable>();
            if (rottable != null)
                rottable.RotProgress += ageTicks;
        }

        private static void DecayGear(Pawn pawn, FloatRange range)
        {
            if (pawn.apparel != null)
            {
                foreach (var apparel in pawn.apparel.WornApparel)
                    Decay(apparel, range);
            }

            if (pawn.equipment != null)
            {
                foreach (var equipment in pawn.equipment.AllEquipmentListForReading)
                    Decay(equipment, range);
            }

            if (pawn.inventory != null)
            {
                foreach (var item in pawn.inventory.innerContainer)
                    Decay(item, range);
            }
        }

        private static void Decay(Thing thing, FloatRange range)
        {
            if (!thing.def.useHitPoints)
                return;

            thing.HitPoints = Mathf.Clamp(Mathf.RoundToInt(thing.MaxHitPoints * range.RandomInRange), 1, thing.MaxHitPoints);
        }

        private IntVec3 FindCell(Map map, IntVec3 center)
        {
            if (CellFinder.TryFindRandomCellNear(center, map, radius, c => c.Standable(map) && c.GetFirstItem(map) == null, out IntVec3 cell))
                return cell;

            return center;
        }
    }
}
