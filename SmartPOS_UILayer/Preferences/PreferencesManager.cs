
using FluentValidation.Resources;
using Microsoft.Win32;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Helpers;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Language;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using me = SmartPOS_UILayer.Preferences.Preference.Language;

namespace SmartPOS_UILayer.Preferences
{
    /// <summary>
    /// Unit Of Work Design Pattern
    /// </summary>
    public class PreferencesManager:IPreferencesManager
    {
        private readonly IEnumerable<IPreferenceApplier> _appliers; 

        public PreferencesManager(
            IEnumerable<IPreferenceApplier>appliers
            ,IThemeManager theme
            ,me.ILanguageManager language)
        {
            _appliers = appliers;
            Theme=theme;
            Language=language;
        }

        public IThemeManager Theme {  get; }  
        public me.ILanguageManager Language { get; } 

        public void ApplyAllFromCurrent(Control root)
        {
            var controls = ControlWalker.Walk(root);
            foreach (Control ctrl in controls)
            {
                //Debug.WriteLine($"{"DEBUG: "}{control.GetType().Name}");
                foreach (var applier in _appliers)
                {
                    applier.Apply(ctrl);
                }
            } 
        }

        public void SaveAllToRegistry((enTheme Theme, enLanguage Lanugage) preferences)
        {
            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
            using (RegistryKey subKey = baseKey?.CreateSubKey(GlobalKeys.RegistryPathKey, writable: true))
            {
                subKey?.SetValue(GlobalKeys.RegistryThemeKey,
                    (int)preferences.Theme, RegistryValueKind.DWord);

                subKey?.SetValue(GlobalKeys.RegistryLanguageKey,
                    (int)preferences.Lanugage, RegistryValueKind.DWord);
            }
        }

        public void GetAllFromRegistry(out (enTheme Theme, enLanguage Lanugage) preferences)
        {
            preferences.Theme = enTheme.Light;
            preferences.Lanugage = enLanguage.English_en;

            if (!Environment.Is64BitProcess)
                return; 

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
            using (RegistryKey subKey = baseKey?.OpenSubKey(GlobalKeys.RegistryPathKey, writable: false))
            {
                if (subKey == null)
                    return;

                preferences.Theme = (enTheme)(int)subKey
                    .GetValue(GlobalKeys.RegistryThemeKey, (int)enTheme.Light);

                preferences.Lanugage = (enLanguage)(int)subKey
                    .GetValue(GlobalKeys.RegistryLanguageKey,(int)enLanguage.English_en);
            } 
        }

        public void SetAllFromRegistry()
        {
            (enTheme Theme, enLanguage Lanugage) preferences;
            GetAllFromRegistry(out preferences);
            this.Theme.Set(preferences.Theme);
            this.Language.Set(preferences.Lanugage);
        }
          
        public void ApplyAllFromRegistry(Control root)
        {
            SetAllFromRegistry();
            ApplyAllFromCurrent(root);
        }
    }
}
