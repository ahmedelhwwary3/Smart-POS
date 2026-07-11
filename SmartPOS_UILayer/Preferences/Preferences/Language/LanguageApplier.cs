using RepositoryLayer.UserPreferences.Enums;
using SmartPOS_UILayer.Localizaation;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Language
{
    public class LanguageApplier : IPreferenceApplier
    {
        private readonly ILanguageManager _languageManager; 
        public LanguageApplier(
            ILanguageManager languageManager)
        {
            _languageManager= languageManager; 
        }
        private readonly ResourceManager 
            _resourceManager = Strings.ResourceManager;

        private string Get(string key)
        {
            return _resourceManager.GetString(key,
                _languageManager.CurrentCulture) ?? key;
        }

        public void Apply(Control control)
        {
            if (!string.IsNullOrEmpty(control.Tag?.ToString())
                    && control.Tag is string key)
            {
                control.Text = Get(key);
            }
        }
    }
}
