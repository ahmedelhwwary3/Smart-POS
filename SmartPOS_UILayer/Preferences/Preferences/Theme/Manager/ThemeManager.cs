using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using SmartPOS_UILayer.Preferences.Helpers;
using SmartPOS_UILayer.Preferences.Preference.Theme.Themes;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Applier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preferences.Theme.Manager
{
    public class ThemeManager:IThemeManager
    { 
        public ThemeStyle Current { get; set; } = LightTheme.Instance;

        public enTheme Mode { get; set; } = enTheme.Light;

        public void Set(enTheme mode)
        {
            Current = mode switch
            {
                enTheme.Midnight => MidnightTheme.Instance,
                enTheme.Dark => DarkTheme.Instance,
                _ => LightTheme.Instance
            }; 
            Mode = mode;
        }
        
    }
}
