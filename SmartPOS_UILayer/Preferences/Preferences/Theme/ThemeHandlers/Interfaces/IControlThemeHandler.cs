using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces
{
    public interface IControlThemeHandler<T>: IGenericControlThemeHandler where T : Control
    { 
        void Apply(T control);
    }
}



