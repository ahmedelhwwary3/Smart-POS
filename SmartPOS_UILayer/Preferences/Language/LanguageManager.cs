using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using SmartPOS_UILayer.Localizaation;
using System.Text;
using SmartPOS_UILayer.Preferences.Theme;
using RepositoryLayer.UserPreferences.Enums;

namespace SmartPOS_UILayer.Preferences.Language
{
    public class LanguageManager
    { 
        public static CultureInfo CurrentCulture { get; private set; }
            = CultureInfo.CurrentCulture;//new CultureInfo("ar-EG");

        public static void SetLanguage(string language)
        {
            CurrentCulture = new CultureInfo(language);
        }

        public static void Set(enLanguage language)  
        {
            CurrentCulture = language switch
            {
                enLanguage.Arabic_ar => new CultureInfo("ar-EG"),
                _ => new CultureInfo("en-US") 
            };
        } 

    }
}
