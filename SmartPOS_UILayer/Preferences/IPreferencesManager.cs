using FluentValidation.Resources;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lng = SmartPOS_UILayer.Preferences.Preference.Language;

namespace SmartPOS_UILayer.Preferences
{
    public interface IPreferencesManager
    {
        void ApplyAllFromCurrent(Control control);
        void ApplyAllFromRegistry(Control control);
        void SaveAllToRegistry((enTheme Theme, enLanguage Lanugage) preferences); 
        void GetAllFromRegistry(out(enTheme Theme, enLanguage Lanugage) preferences);
        void SetAllFromRegistry();
        IThemeManager Theme { get; }
        lng.ILanguageManager Language { get; }
    }
}
