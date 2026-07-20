using SmartPOS_UILayer.Localizaation;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preferences.Language.Applier
{
    public interface ILanguageApplier : IPreferenceApplier
    {
        string Get(string key); 
    }
}
