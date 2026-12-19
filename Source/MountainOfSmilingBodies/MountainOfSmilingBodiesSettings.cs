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
            Scribe_Values.Look(ref escapeChancePerHour, "escapeChancePerHour", 0.5f);
            Scribe_Values.Look(ref escapeCorpseRadius, "escapeCorpseRadius", 50);
            Scribe_Values.Look(ref bodiesPerStage, "bodiesPerStage", 3);
            Scribe_Values.Look(ref bodySeekRadius, "bodySeekRadius", 40);
        }

    }
}
