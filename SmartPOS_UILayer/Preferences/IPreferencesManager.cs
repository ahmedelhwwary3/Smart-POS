using FluentValidation.Resources;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences
{
    public interface IPreferencesManager
    {
        void ApplyAllFromCurrent(Control control);
        void ApplyAllFromRegistry(Control control);
        void SaveAllToRegistry((enTheme Theme, enLanguage Lanugage) preferences); 
        void GetAllFromRegistry(out(enTheme Theme, enLanguage Lanugage) preferences);
        void SetAllFromRegistry(); 
        public void ApplyThemeFromCurrent(Control root);
        public void ApplyLanguageFromCurrent(Control root);
        IThemeManager Theme { get; }
        Preferences.Language.Manager.ILanguageManager Language { get; }
    }
}
