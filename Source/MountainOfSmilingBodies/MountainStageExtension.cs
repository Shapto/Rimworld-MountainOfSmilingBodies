using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace MountainOfSmilingBodies
{
    /// <summary>
    /// Links the stages together so growing and shrinking is XML.
    /// </summary>
    public class MountainStageExtension : DefModExtension
    {
        public int stage;
        public PawnKindDef nextStageKind;
        public PawnKindDef previousStageKind;
    }

}
