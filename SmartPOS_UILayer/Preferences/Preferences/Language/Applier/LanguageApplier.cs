using SmartPOS_UILayer.Localizaation;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using SmartPOS_UILayer.Preferences.Preferences.Language.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preferences.Language.Applier
{
    public class LanguageApplier : ILanguageApplier
    {
        private readonly ILanguageManager _languageManager;
        private readonly ResourceManager _resources;

        public LanguageApplier(
            ILanguageManager languageManager)
        {
            _languageManager= languageManager;
            _resources = Strings.ResourceManager;
        }
        
        public string Get(string key)
        {
            return _resources.GetString(key,
                _languageManager.Current) ?? key;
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
