using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using SmartPOS_UILayer.Localizaation;
using System.Text; 
using RepositoryLayer.UserPreferences.Enums;

namespace SmartPOS_UILayer.Preferences.Preference.Language
{
    public class LanguageManager:ILanguageManager
    {
        public CultureInfo CurrentCulture { get; set; }
            = new CultureInfo("en-US");

        public enLanguage CurrentMode { get; set; }
            = enLanguage.English_en;
         
        public void Set(enLanguage language)  
        {
            CultureInfo.CurrentCulture = language switch
            {
                enLanguage.Arabic_ar => new CultureInfo("ar-EG"),
                _ => new CultureInfo("en-US") 
            };
            CurrentMode = language;
        }  
    }
}
