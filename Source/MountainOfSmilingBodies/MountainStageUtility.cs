using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;
using Verse.AI;
using Verse.Noise;

namespace MountainOfSmilingBodies
{
    public static class MountainStageUtility
    {
        /// <summary>
        /// Replaces a mountain with the pawn of another stage, in the same spot.
        /// </summary>
        public static Pawn ChangeStage(Pawn oldMountain, PawnKindDef newKind, bool growing)
        {
            IntVec3 position = oldMountain.Position;
            Map map = oldMountain.Map;
            Rot4 rotation = oldMountain.Rotation;
            PawnDuty duty = oldMountain.mindState.duty;
            bool wasSelected = Find.Selector.IsSelected(oldMountain);

            Pawn newMountain = PawnGenerator.GeneratePawn(new PawnGenerationRequest(newKind, oldMountain.Faction));

            oldMountain.Destroy(DestroyMode.Vanish);
            GenSpawn.Spawn(newMountain, position, map, rotation);

            newMountain.mindState.duty = duty;
            if (wasSelected)
            {
                Find.Selector.Select(newMountain);
            }

            float effectScale = growing ? 3f : 1.5f;
            FleckMaker.Static(position, map, FleckDefOf.PsycastAreaEffect, effectScale);

            return newMountain;
        }
    }
}
