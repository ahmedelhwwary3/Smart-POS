using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using SmartPOS_UILayer.Localizaation;
using System.Text;
using RepositoryLayer.Repositories.UserPreferences.Enums;

namespace SmartPOS_UILayer.Preferences.Preference.Language
{
    public class LanguageManager:ILanguageManager
    {
        public CultureInfo Current { get; set; }

        public enLanguage CurrentMode { get; set; } 
         
        public void Set(enLanguage language)  
        {
            Current = language switch
            {
                enLanguage.Arabic_ar => new CultureInfo("ar-EG"),
                _ => new CultureInfo("en-US") 
            };
            CurrentMode = language;
        }  
    }
}
