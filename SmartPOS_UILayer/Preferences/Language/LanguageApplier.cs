using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using SmartPOS_UILayer.Localizaation;
using System.Text;
using SmartPOS_UILayer.Preferences.Theme;

namespace SmartPOS_UILayer.Preferences.Language
{
    public class LanguageApplier:IPreferenceApplier
    {
        private static readonly ResourceManager _resourceManager = Strings.ResourceManager;


        public static CultureInfo CurrentCulture { get; private set; }
            = CultureInfo.CurrentCulture;// new CultureInfo("ar");

        public static void SetLanguage(string language)
        {
            CurrentCulture = new CultureInfo(language);
        }

        public static void SetLanguage(CultureInfo culture)
        {
            CurrentCulture = culture;
        }

        public static string Get(string key)
        {
            return _resourceManager.GetString(key, CurrentCulture) ?? key;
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
