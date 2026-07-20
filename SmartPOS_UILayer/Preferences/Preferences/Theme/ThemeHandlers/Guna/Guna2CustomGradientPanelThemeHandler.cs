using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2CustomGradientPanelThemeHandler : IControlThemeHandler<Guna2CustomGradientPanel>
    {
        private readonly IThemeManager _themeManager;
        public Guna2CustomGradientPanelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2CustomGradientPanel);
        }

        public void Apply(Guna2CustomGradientPanel control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.SurfaceBackground;
            control.FillColor2 = theme.SurfaceBackground;
            control.FillColor3 = theme.SurfaceBackground;
            control.FillColor4 = theme.SurfaceBackground;

            control.BorderColor = theme.BorderColor;
            control.BorderThickness = theme.BorderThickness;
            control.BorderRadius = theme.BorderRadius;
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2CustomGradientPanel)control);
        }
    }
}



