
using FluentValidation.Resources;
using Microsoft.Win32;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Helpers;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Applier;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using me=SmartPOS_UILayer.Preferences.Preferences.Language.Manager;

namespace SmartPOS_UILayer.Preferences
{
    /// <summary>
    /// Unit Of Work Design Pattern
    /// </summary>
    public class PreferencesManager:IPreferencesManager
    { 
        private readonly ILanguageApplier _languageApplier;
        private readonly IThemeApplier _themeApplier;

        public PreferencesManager(
            ILanguageApplier languageApplier
            ,IThemeApplier themeApplier
            , IThemeManager themeManager
            ,me.ILanguageManager languageManager)
        {
            _languageApplier= languageApplier;
            _themeApplier= themeApplier;
            Theme=themeManager;
            Language=languageManager;
        }

        public IThemeManager Theme {  get; }  
        public me.ILanguageManager Language { get; } 

        public void ApplyAllFromCurrent(Control root)
        {
            var controls = ControlWalker.Walk(root);
            foreach (Control ctrl in controls)
            { 
                _languageApplier.Apply(ctrl);
                _themeApplier.Apply(ctrl);
            } 
        } 

        public void SaveAllToRegistry((enTheme Theme, enLanguage Lanugage) preferences)
        {
            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
            using (RegistryKey subKey = baseKey?.CreateSubKey(RegistryKeys.RegistryPathKey, writable: true))
            {
                subKey?.SetValue(RegistryKeys.RegistryThemeKey,
                    (int)preferences.Theme, RegistryValueKind.DWord);

                subKey?.SetValue(RegistryKeys.RegistryLanguageKey,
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
            using (RegistryKey subKey = baseKey?.OpenSubKey(RegistryKeys.RegistryPathKey, writable: false))
            {
                if (subKey == null)
                    return;

                preferences.Theme = (enTheme)(int)subKey
                    .GetValue(RegistryKeys.RegistryThemeKey, (int)enTheme.Light);

                preferences.Lanugage = (enLanguage)(int)subKey
                    .GetValue(RegistryKeys.RegistryLanguageKey,(int)enLanguage.English_en);
            } 
        }

        public void ApplyThemeFromCurrent(Control root)
        {
            var controls = ControlWalker.Walk(root);
            foreach (Control ctrl in controls)
            {
                _themeApplier.Apply(ctrl);
            }
        }

        public void ApplyLanguageFromCurrent(Control root)
        {
            var controls = ControlWalker.Walk(root);
            foreach (Control ctrl in controls)
            {
                _languageApplier.Apply(ctrl);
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
