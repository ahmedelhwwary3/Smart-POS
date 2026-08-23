using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preferences.Theme.ThemeHandlers.Guna
{
    public class Guna2ShadowPanelThemeHandler : IControlThemeHandler<Guna2ShadowPanel>
    {
        private readonly IThemeManager _themeManager;
        public Guna2ShadowPanelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2ShadowPanel);
        }
        public void Apply(Guna2ShadowPanel control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.SurfaceBackground;
            control.BackColor = theme.WindowBackground;
             
            control.ShadowColor = theme.BorderColor;
            control.ShadowDepth = 8;

            control.Margin = new Padding(0);
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2ShadowPanel)control);
        }
    }
}
