using System;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using PinABuildCost;
using SuperFantasyKingdom;

internal static class ConfigurationChecks
{
    internal static void Run(Action<bool, string> check)
    {
        string fixture = Environment.GetEnvironmentVariable("PIN_CHECKPOINT_FIXTURE");
        AccessTools.Method(typeof(Paths), "SetExecutablePath").Invoke(null,
            new object[] { Path.Combine(fixture, "Fixture.exe"), null, null, null });
        string configPath = Path.Combine(fixture, "options.cfg");
        var config = new ConfigFile(configPath, false) { SaveOnConfigSet = false };
        var settings = new PinSettings(config);
        check(settings.Checklist.Value == ChecklistMode.Full && settings.Placement.Value == HudPlacement.Automatic &&
            !settings.ReadyNotification.Value && settings.AllowsShortcut(false) && settings.AllowsShortcut(true),
            "fresh configuration keeps the full checklist, automatic placement, and both shortcuts without alerts");
        config["Shortcuts", "KeyboardShortcut"].BoxedValue = false;
        check(!settings.AllowsShortcut(false) && settings.AllowsShortcut(true), "disabling keyboard Tab leaves the controller shortcut enabled");
        config["Shortcuts", "KeyboardShortcut"].BoxedValue = true;
        config["Shortcuts", "ControllerShortcut"].BoxedValue = false;
        check(settings.AllowsShortcut(false) && !settings.AllowsShortcut(true), "disabling the controller shortcut leaves keyboard Tab enabled");
        settings.Checklist.Value = ChecklistMode.Compact;
        settings.Placement.Value = HudPlacement.PreferRight;
        settings.ReadyNotification.Value = true;
        config.Save();
        var reloaded = new PinSettings(new ConfigFile(configPath, false) { SaveOnConfigSet = false });
        check(reloaded.Checklist.Value == ChecklistMode.Compact && reloaded.Placement.Value == HudPlacement.PreferRight &&
            reloaded.ReadyNotification.Value && reloaded.AllowsShortcut(false) && !reloaded.AllowsShortcut(true),
            "configured options round-trip through the profile configuration file");

        var price = new[] { new ResourceAmount(ResourceType.Board, 5), new ResourceAmount(ResourceType.Stone, 2) };
        var shortStock = PinTarget.Describe(price, t => t == ResourceType.Board ? 3 : 2, t => t.ToString());
        var pending = PinTarget.Describe(price, _ => 5, t => t.ToString(), permitted: _ => false);
        var ready = PinTarget.Describe(price, _ => 5, t => t.ToString());
        check(shortStock.VisibleItems(ChecklistMode.Full).Select(i => i.Caption(ChecklistMode.Full, true))
                .SequenceEqual(new[] { "Board · 3/5 · 2 short", "Stone · 2/2" }),
            "Full preserves the quantity, shortage, and checked material rows");
        check(shortStock.VisibleItems(ChecklistMode.MissingOnly).Single().Resource == ResourceType.Board &&
            !ready.VisibleItems(ChecklistMode.MissingOnly).Any() && ready.Status == CostChecklist.Ready &&
            !pending.VisibleItems(ChecklistMode.MissingOnly).Any() && pending.Status == "Requirements Pending" &&
            !CostChecklist.Unavailable.VisibleItems(ChecklistMode.MissingOnly).Any() && CostChecklist.Unavailable.Status == "Cost Unavailable",
            "Missing Only filters satisfied rows while preserving native readiness, other requirements, and unknown cost");
        var compact = shortStock.VisibleItems(ChecklistMode.Compact).ToArray();
        check(compact.Length == 2 && compact[0].Caption(ChecklistMode.Compact, true) == "3/5" &&
            compact[0].Caption(ChecklistMode.Compact, false) == "Board · 3/5" &&
            compact[1].Caption(ChecklistMode.Compact, true) == "2/2" && compact[1].IsMet,
            "Compact keeps quantities and checks, with a resource name fallback when an icon cannot be shown");

        string attempts = "";
        bool Left(bool fits) { attempts += "L"; return fits; }
        bool Right(bool fits) { attempts += "R"; return fits; }
        check(PinHud.TryPlaceSides(HudPlacement.Automatic, () => Left(true), () => Right(true)) && attempts == "L",
            "Automatic prefers the original left-side placement");
        attempts = "";
        check(PinHud.TryPlaceSides(HudPlacement.PreferLeft, () => Left(false), () => Right(true)) && attempts == "LR",
            "Prefer Left falls back when placement on the left is blocked");
        attempts = "";
        check(PinHud.TryPlaceSides(HudPlacement.PreferRight, () => Left(true), () => Right(true)) && attempts == "R",
            "Prefer Right places on the right when clear");
        attempts = "";
        check(PinHud.TryPlaceSides(HudPlacement.PreferRight, () => Left(true), () => Right(false)) && attempts == "RL",
            "Prefer Right falls back when placement on the right is blocked");
        attempts = "";
        check(!PinHud.TryPlaceSides(HudPlacement.PreferRight, () => Left(false), () => Right(false)) && attempts == "RL",
            "neither placement preference overrides the HUD clearance check");

        string receipts = Path.Combine(fixture, "ready-receipts");
        check(AccessTools.Method(typeof(AlertManager), nameof(AlertManager.DisplayMessage), new[] { typeof(string), typeof(string) }) != null,
            "game assembly exposes the native nonmodal alert used by Ready notifications");
        var notice = new ReadyNotification(receipts);
        check(!notice.ReachedReady(CostChecklist.Unavailable) && !notice.ReachedReady(ready) && !Directory.Exists(receipts),
            "an already-ready pin and a first readable Ready after unknown cost stay quiet");
        check(!notice.ReachedReady(shortStock) && !notice.ReachedReady(pending) && notice.ReachedReady(ready) &&
            !notice.ReachedReady(shortStock) && !notice.ReachedReady(ready),
            "a real Ready transition alerts once despite stock dropping or repeated polls");
        notice.Reset();
        check(!notice.ReachedReady(pending) && !notice.ReachedReady(CostChecklist.Unavailable) && notice.ReachedReady(ready),
            "Requirements Pending can become Ready and an unreadable poll does not discard that pending state");

        var storage = new CheckpointOffer { kind = "castle-storage", asset = "Castle", x = 4, y = 2, tier = 1 };
        var restoredStorage = new CheckpointOffer { kind = "castle-storage", asset = "Castle", x = 4, y = 2, tier = 1 };
        var wall = new CheckpointOffer { kind = "castle-wall", asset = "Castle", x = 4, y = 2, tier = 1 };
        var otherBuilding = new CheckpointOffer { kind = "castle-storage", asset = "Castle", x = 6, y = 2, tier = 1 };
        var reloadedNotice = new ReadyNotification(receipts);
        check(notice.TryRecord("run-a", Races.Human, storage) &&
            !reloadedNotice.TryRecord("run-a", Races.Human, restoredStorage),
            "a reloaded checkpoint cannot repeat a recorded Ready alert for the same purchase");
        check(reloadedNotice.TryRecord("run-a", Races.Human, wall) && reloadedNotice.TryRecord("run-a", Races.Human, otherBuilding) &&
            reloadedNotice.TryRecord("run-a", Races.Undead, storage) && reloadedNotice.TryRecord("run-b", Races.Human, storage),
            "different purchases, building instances, kingdoms, and runs have separate Ready alerts");
        check(!notice.TryRecord(null, Races.Human, storage) && !notice.TryRecord("run-a", Races.Human, null),
            "an alert requires an identifiable native run and purchase");
    }
}
