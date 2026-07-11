using FluentValidation.Resources;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lng= SmartPOS_UILayer.Preferences.Preference.Language;

namespace SmartPOS_UILayer.Preferences
{
    public interface IPreferencesManager
    {
        void ApplyAll(Form form);
        void SaveAllToRegistry(); 
        void GetAllFromRegistry();
        IThemeManager ThemeManager { get; }
        lng.ILanguageManager LanguageManager { get; }
    }
}
