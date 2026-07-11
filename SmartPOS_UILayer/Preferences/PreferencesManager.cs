
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation.Resources;
using SmartPOS_UILayer.Preferences.Helpers; 
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using lng=SmartPOS_UILayer.Preferences.Preference.Language;

namespace SmartPOS_UILayer.Preferences
{
    /// <summary>
    /// Unit Of Work Design Pattern
    /// </summary>
    public class PreferencesManager:IPreferencesManager
    {
        private readonly IEnumerable<IPreferenceApplier> _appliers;
        public PreferencesManager(IEnumerable<IPreferenceApplier>appliers)
        {
            _appliers = appliers;
            ThemeManager=new ThemeManager();
            LanguageManager=new lng.LanguageManager();
        }

        public IThemeManager ThemeManager {  get; } 

        public lng.ILanguageManager LanguageManager { get; } 

        public void ApplyAll(Form form)
        {
            var controls = ControlWalker.Walk(form);
            foreach (Control control in controls)
            {
                foreach (var applier in _appliers)
                {
                    applier.Apply(control);
                }
            } 
        }

        public void SaveAllToRegistry()
        {
            //ThemeManager.CurrentMode;
            //LanguageManager.CurrentCulture;
        }

        public void GetAllFromRegistry()
        {
            //ThemeManager.CurrentMode;
            //LanguageManager.CurrentCulture;
        }
    }
}
