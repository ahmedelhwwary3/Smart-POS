using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public interface IControlThemeHandler<T>: IGenericControlThemeHandler where T : Control
    { 
        void Apply(T control);
    }
}

