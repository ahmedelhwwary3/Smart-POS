using RepositoryLayer.Repositories.UserPreferences.Enums;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Theme.Themes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preferences.Theme.Manager
{
    public interface IThemeManager:IPreferenceManager<enTheme>
    {
        ThemeStyle Current { get; set; }
    }
}
