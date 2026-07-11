using RepositoryLayer.UserPreferences.Enums;
using SmartPOS_UILayer.Preferences.Preference.Theme.Themes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Theme
{
    public class ThemeManager:IThemeManager
    {
        public ThemeStyle CurrentTheme { get; set; } = LightTheme.Instance;

        public enTheme CurrentMode { get; set; } = enTheme.Light;

        public void Set(enTheme mode)
        {
            CurrentTheme = mode switch
            {
                enTheme.Light => LightTheme.Instance,
                enTheme.Dark => DarkTheme.Instance,
                enTheme.HighContrast => MidnightTheme.Instance,
                _ => LightTheme.Instance
            }; 
            CurrentMode = mode;
        } 
    }
}
