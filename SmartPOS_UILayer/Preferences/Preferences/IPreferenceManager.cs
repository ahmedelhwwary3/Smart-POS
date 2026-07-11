using RepositoryLayer.UserPreferences.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference
{
    public interface IPreferenceManager<T>
    {
        void Set(T mode);
        T CurrentMode { get; set; }
    }
}
