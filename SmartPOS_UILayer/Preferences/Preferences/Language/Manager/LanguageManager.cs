using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using SmartPOS_UILayer.Localizaation;
using SmartPOS_UILayer.Preferences.Helpers;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Text;

namespace SmartPOS_UILayer.Preferences.Preferences.Language.Manager
{
    public class LanguageManager:ILanguageManager
    {   

        public CultureInfo Current { get; set; }

        public enLanguage Mode { get; set; } 
         
        public void Set(enLanguage language)  
        {
            Current = language switch
            {
                enLanguage.Arabic_ar => new CultureInfo("ar-EG"),
                _ => new CultureInfo("en-US") 
            };
            Mode = language;
        }
         
    }
}
