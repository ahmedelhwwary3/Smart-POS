using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using SmartPOS_UILayer._Localizaation;
using System.Text;
using SmartPOS_UILayer.Preferences.Theme;

namespace SmartPOS_UILayer.Preferences.Language
{
    public class LanguageManager
    { 
        public static CultureInfo CurrentCulture { get; private set; }
            = CultureInfo.CurrentCulture; /*new CultureInfo("ar");*/

        public static void SetLanguage(string language)
        {
            CurrentCulture = new CultureInfo(language);
        }

        public static void SetLanguage(CultureInfo culture)
        {
            CurrentCulture = culture;
        }
          
    }
}
