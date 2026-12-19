using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace MountainOfSmilingBodies
{
    public class MountainOfSmilingBodiesMod : Mod
    {
        public static MountainOfSmilingBodiesSettings Settings;

        public MountainOfSmilingBodiesMod(ModContentPack content) : base(content)
        {
            // TOOLS: GetSettings<MountainOfSmilingBodiesSettings>(), new Harmony("shapto.mountainofsmilingbodies"), harmony.PatchAll()
        }

        public override string SettingsCategory() => "Mountain of Smiling Bodies";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            // TOOLS: Listing_Standard, listing.Begin(inRect), listing.Label(string), listing.Slider(float value, float min, float max),
            //        Mathf.RoundToInt for the integer settings, "Key".Translate(value) for labels, listing.End()
        }
    }
}
