using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers
{
    public class PanelThemeHandler:IControlThemeHandler<Panel>
    {
        private readonly IThemeManager _themeManager;
        public PanelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Panel);
        }

        public void Apply(Panel control)
        {
            var theme = _themeManager.Current;

            control.BackColor = theme.SurfaceBackground;
        }

        public void Apply(Control control)
        {
            Apply((Panel)control);
        }
    }
}




