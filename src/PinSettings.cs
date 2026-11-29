using BepInEx.Configuration;

namespace PinABuildCost
{
    internal enum ChecklistMode { Full, MissingOnly, Compact }
    internal enum HudPlacement { Automatic, PreferLeft, PreferRight }

    internal sealed class PinSettings
    {
        internal ConfigEntry<ChecklistMode> Checklist { get; }
        internal ConfigEntry<HudPlacement> Placement { get; }
        internal ConfigEntry<bool> ReadyNotification { get; }
        private readonly ConfigEntry<bool> keyboardShortcut, controllerShortcut;

        internal PinSettings(ConfigFile config)
        {
            Checklist = config.Bind("HUD", "Checklist", ChecklistMode.Full,
                "Full shows every material and shortage. MissingOnly hides checked rows. Compact uses shorter quantity labels.");
            Placement = config.Bind("HUD", "Placement", HudPlacement.Automatic,
                "Automatic uses the game's available HUD space. PreferLeft and PreferRight try that side first and fall back if blocked.");
            ReadyNotification = config.Bind("Notifications", "ReadyNotification", false,
                "Use the game's alert when the pinned purchase first becomes available. Already-ready pins and replayed alerts stay quiet.");
            keyboardShortcut = config.Bind("Shortcuts", "KeyboardShortcut", true,
                "Use the game's UI/Tab binding for pin actions with keyboard and mouse. Mouse clicks still work when disabled.");
            controllerShortcut = config.Bind("Shortcuts", "ControllerShortcut", true,
                "Use the game's UI/Tab binding for pin actions with a controller. Focused confirmation still works when disabled.");
        }

        internal bool AllowsShortcut(bool controller) => controller ? controllerShortcut.Value : keyboardShortcut.Value;
    }
}
