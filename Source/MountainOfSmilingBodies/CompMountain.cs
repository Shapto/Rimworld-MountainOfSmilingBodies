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
            // TOOLS: MountainOfSmilingBodiesMod.Settings.bodiesPerStage, StageExtension.nextStageKind (null at stage 3),
            //        MountainStageUtility.ChangeStage(Mountain, kind, growing: true)
        }

        public override void PostExposeData()
        {
            // TOOLS: Scribe_Values.Look(ref bodiesEatenThisStage, "bodiesEatenThisStage", 0)
        }
    }

    public class CompProperties_Mountain : CompProperties
    {
        public CompProperties_Mountain() => compClass = typeof(CompMountain);
    }
}
