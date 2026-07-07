using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces
{
    public interface IGenericControlThemeHandler
    {
        bool CanHandle(Control control);
        void Apply(Control control);
    }
}

