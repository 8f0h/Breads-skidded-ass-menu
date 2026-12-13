using IIDKQuest.Classes;
using UnityEngine;
using static IIDKQuest.Menu.Main;

namespace IIDKQuest.Menu
{
    internal class Themes
    {
        public class Theme
        {
            public string name;
            public Color background;
            public Color buttonBase;
            public Color disabledButton;
            public Color enabledButton;
            public Color disabledText;
            public Color enabledText;
            public Color menuText;

            public Theme(string name, Color background, Color buttonBase, Color disabledButton, Color enabledButton, Color disabledText, Color enabledText, Color menuText)
            {
                this.name = name;
                this.background = background;
                this.buttonBase = buttonBase;
                this.disabledButton = disabledButton;
                this.enabledButton = enabledButton;
                this.disabledText = disabledText;
                this.enabledText = enabledText;
                this.menuText = menuText;
            }
        }

        public static string activeTheme = "Default";

        public static readonly Theme[] themes = new Theme[]
        {
            // name, background, buttonBase (nav/prev/next fills), disabled body, enabled body, disabled text, enabled text, title/fps/ping text
            new Theme("Default", new Color(0f, 0f, 0f), new Color(0.054f, 0.054f, 0.054f), Color.black, new Color(0.054f, 0.054f, 0.054f), Color.white, Color.green, Color.white),
            new Theme("Mint", new Color(0.60f, 0.94f, 0.82f), new Color(0.04f, 0.32f, 0.15f), new Color(0.04f, 0.32f, 0.15f), new Color(0.55f, 0.93f, 0.60f), Color.white, new Color(0.03f, 0.25f, 0.12f), new Color(0.03f, 0.25f, 0.12f)),
            new Theme("Blood", new Color(0.10f, 0.01f, 0.02f), new Color(0.30f, 0.02f, 0.04f), new Color(0.30f, 0.02f, 0.04f), new Color(0.85f, 0.12f, 0.15f), Color.white, Color.white, Color.white),
            new Theme("Ocean", new Color(0.02f, 0.07f, 0.15f), new Color(0.04f, 0.18f, 0.35f), new Color(0.04f, 0.18f, 0.35f), new Color(0.20f, 0.60f, 0.90f), Color.white, Color.white, Color.white),
            new Theme("Sunset", new Color(0.18f, 0.06f, 0.12f), new Color(0.45f, 0.20f, 0.10f), new Color(0.45f, 0.20f, 0.10f), new Color(0.98f, 0.55f, 0.25f), Color.white, new Color(0.25f, 0.08f, 0.05f), new Color(0.98f, 0.85f, 0.70f)),
            new Theme("Midnight", new Color(0.05f, 0.04f, 0.12f), new Color(0.12f, 0.10f, 0.30f), new Color(0.12f, 0.10f, 0.30f), new Color(0.45f, 0.35f, 0.95f), Color.white, Color.white, Color.white),
            new Theme("Bubblegum", new Color(0.98f, 0.75f, 0.87f), new Color(0.75f, 0.30f, 0.55f), new Color(0.75f, 0.30f, 0.55f), new Color(0.99f, 0.65f, 0.85f), Color.white, new Color(0.45f, 0.08f, 0.30f), new Color(0.45f, 0.08f, 0.30f)),
        };

        public static void Apply(string name)
        {
            for (int i = 0; i < themes.Length; i++)
            {
                if (themes[i].name != name)
                {
                    continue;
                }

                Theme t = themes[i];
                Settings.backgroundColor = new ExtGradient { colors = GetSolidGradient(t.background), isRainbow = false };
                Settings.ButtonColor = t.buttonBase;
                Settings.buttonColors[0] = new ExtGradient { colors = GetSolidGradient(t.disabledButton), isRainbow = false };
                Settings.buttonColors[1] = new ExtGradient { colors = GetSolidGradient(t.enabledButton), isRainbow = false };
                Settings.textColors[0] = t.disabledText;
                Settings.textColors[1] = t.enabledText;
                Settings.menuTextColor = t.menuText;
                activeTheme = name;

                int category = Buttons.GetCategory("Themes");
                if (category >= 0)
                {
                    ButtonInfo[] themeButtons = Buttons.buttons[category];
                    for (int b = 0; b < themeButtons.Length; b++)
                    {
                        themeButtons[b].enabled = themeButtons[b].buttonText == name;
                    }
                }
                return;
            }
        }
    }
}
