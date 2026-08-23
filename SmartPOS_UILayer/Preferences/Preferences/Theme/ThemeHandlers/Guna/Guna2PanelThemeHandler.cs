using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2PanelThemeHandler : IControlThemeHandler<Guna2Panel>
    {
        private readonly IThemeManager _themeManager;
        public Guna2PanelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2Panel);
        }

        public void Apply(Guna2Panel control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.SurfaceBackground;
            control.BackColor = theme.WindowBackground;
            control.Margin = new Padding(0);
            control.BorderColor = theme.BorderColor;
            control.BorderThickness = 1;
            control.BorderRadius =10;
        }

        public void Apply(Control control)
        {
            Apply((Guna2Panel)control);
        }
    }
}



