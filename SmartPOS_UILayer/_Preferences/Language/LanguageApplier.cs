using SmartPOS_UILayer._Localizaation;
using SmartPOS_UILayer.Preferences.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Language
{
    public class LanguageApplier : IPreferenceApplier
    {
        private static readonly ResourceManager 
            _resourceManager = Strings.ResourceManager;

        public static string Get(string key)
        {
            return _resourceManager.GetString(key,
                LanguageManager.CurrentCulture) ?? key;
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
