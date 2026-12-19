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
            int bodiesPerStage = MountainOfSmilingBodiesMod.Settings.bodiesPerStage;
            if (bodiesEatenThisStage >= bodiesPerStage && StageExtension.nextStageKind != null)
            {
                MountainStageUtility.ChangeStage(Mountain, StageExtension.nextStageKind, growing: true);
            }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            // TOOLS: if (!DebugSettings.ShowDevGizmos) yield break;
            //        new Command_Action { defaultLabel = "DEV: Grow", action = () => ... }
            //        StageExtension.nextStageKind (skip when null), MountainStageUtility.ChangeStage(Mountain, kind, true)
            //        Same again for "DEV: Shrink" with previousStageKind and false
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
