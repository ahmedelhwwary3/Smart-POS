using RepositoryLayer.Repositories.UserPreferences.Enums;
using SmartPOS_UILayer.Preferences.Preference;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preferences.Language.Manager
{
    public interface ILanguageManager:IPreferenceManager<enLanguage>
    {
        CultureInfo Current { get; set; }
    }
}
