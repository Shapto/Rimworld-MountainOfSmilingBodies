using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;
using UnityEngine;

namespace MountainOfSmilingBodies
{
    public class MountainOfSmilingBodiesMod : Mod
    {
        public static MountainOfSmilingBodiesSettings Settings;

        public MountainOfSmilingBodiesMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<MountainOfSmilingBodiesSettings>();
            new Harmony("shapto.mountainofsmilingbodies").PatchAll(typeof(MountainOfSmilingBodiesMod).Assembly);
        }

        public override string SettingsCategory() => "Mountain of Smiling Bodies";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label("MountainOfSmilingBodies_SettingEscapeChancePerHour".Translate(Settings.escapeChancePerHour.ToStringPercent()));
            Settings.escapeChancePerHour = listing.Slider(Settings.escapeChancePerHour, 0f, 1f);
            listing.Label("MountainOfSmilingBodies_SettingEscapeCorpseRadius".Translate(Settings.escapeCorpseRadius));
            Settings.escapeCorpseRadius = Mathf.RoundToInt(listing.Slider(Settings.escapeCorpseRadius, 10f, 100f));
            listing.Label("MountainOfSmilingBodies_SettingBodiesPerStage".Translate(Settings.bodiesPerStage));
            Settings.bodiesPerStage = Mathf.RoundToInt(listing.Slider(Settings.bodiesPerStage, 1f, 20f));
            listing.Label("MountainOfSmilingBodies_SettingBodySeekRadius".Translate(Settings.bodySeekRadius));
            Settings.bodySeekRadius = Mathf.RoundToInt(listing.Slider(Settings.bodySeekRadius, 10f, 100f));

            listing.End();
        }

    }
}
