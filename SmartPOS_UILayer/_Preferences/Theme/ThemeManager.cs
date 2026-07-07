using SmartPOS_UILayer.Preferences.Theme.Themes;
using SmartPOS_UILayer.Preferences.Theme.Themes.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme
{
    public static class ThemeManager
    {
        public static ThemeStyle Current { get; private set; } = HighContrastTheme.Instance;

        public static enThemeMode CurrentMode { get; private set; } = enThemeMode.Light;

        public static void SetTheme(enThemeMode mode)
        {
            Current = mode switch
            {
                enThemeMode.Light => LightTheme.Instance,
                enThemeMode.Dark => DarkTheme.Instance,
                enThemeMode.HighContrast => HighContrastTheme.Instance,
                _ => LightTheme.Instance
            };

            CurrentMode = mode;
        }
    }
}
