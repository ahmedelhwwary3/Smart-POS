using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preferences.Theme.Applier
{
    public class ThemeApplier:IThemeApplier
    {
        private readonly IEnumerable<IGenericControlThemeHandler> _handlers;

        public ThemeApplier(IEnumerable<IGenericControlThemeHandler>handlers)
        {
            _handlers=handlers;
        }
          
        public void Apply(Control control)
        {
            foreach (var handler in _handlers)
            { 
                if (handler.CanHandle(control))
                {
                    handler.Apply(control);
                    return;
                }
            }
        } 
    }
}
