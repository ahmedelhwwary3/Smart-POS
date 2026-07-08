using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Theme;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer._Preferences.Theme.ThemeHandlers
{
    public class PanelThemeHandler:IControlThemeHandler<Panel>
    {
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Panel);
        }

        public void Apply(Panel control)
        {
            var theme = ThemeManager.Current;

            control.BackColor = theme.SurfaceBackground;
        }

        public void Apply(Control control)
        {
            Apply((Panel)control);
        }
    }
}


