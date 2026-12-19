using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace MountainOfSmilingBodies
{
    public class MountainOfSmilingBodiesSettings : ModSettings
    {
        public float escapeChancePerHour = 0.5f;
        public int escapeCorpseRadius = 50;
        public int bodiesPerStage = 3;
        public int bodySeekRadius = 40;

        public override void ExposeData()
        {
            // TOOLS: Scribe_Values.Look(ref field, "fieldName", defaultValue) for each field
        }
    }
}
