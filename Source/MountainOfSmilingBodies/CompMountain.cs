using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace MountainOfSmilingBodies
{
    /// <summary>
    /// Per-pawn state: how many bodies were eaten toward the next stage. Carried over when the pawn is swapped.
    /// </summary>
    public class CompMountain : ThingComp
    {
        public int bodiesEatenThisStage;

        public Pawn Mountain => (Pawn)parent;

        public MountainStageExtension StageExtension => parent.def.GetModExtension<MountainStageExtension>();

        public void Notify_BodyConsumed()
        {
            bodiesEatenThisStage++;
            int bodiesPerStage = MountainOfSmilingBodiesMod.Settings.bodiesPerStage;
            if (bodiesEatenThisStage >= bodiesPerStage && StageExtension.nextStageKind != null)
            {
                MountainStageUtility.ChangeStage(Mountain, StageExtension.nextStageKind, growing: true);
            }
        }

        /// <summary>
        /// Dev gizmos that jump the mountain to the next or previous stage.
        /// </summary>
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (!DebugSettings.ShowDevGizmos)
            {
                yield break;
            }

            PawnKindDef nextStageKind = StageExtension?.nextStageKind;
            if (nextStageKind != null)
            {
                yield return new Command_Action
                {
                    defaultLabel = "DEV: Grow",
                    action = () => MountainStageUtility.ChangeStage(Mountain, nextStageKind, growing: true)
                };
            }

            PawnKindDef previousStageKind = StageExtension?.previousStageKind;
            if (previousStageKind != null)
            {
                yield return new Command_Action
                {
                    defaultLabel = "DEV: Shrink",
                    action = () => MountainStageUtility.ChangeStage(Mountain, previousStageKind, growing: false)
                };
            }
        }


        public override void PostExposeData()
        {
            Scribe_Values.Look(ref bodiesEatenThisStage, "bodiesEatenThisStage", 0);
        }
    }

    public class CompProperties_Mountain : CompProperties
    {
        public CompProperties_Mountain() => compClass = typeof(CompMountain);
    }
}
