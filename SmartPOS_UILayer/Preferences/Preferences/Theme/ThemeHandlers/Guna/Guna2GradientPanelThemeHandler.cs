using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2GradientPanelThemeHandler : IControlThemeHandler<Guna2GradientPanel>
    {
        private readonly IThemeManager _themeManager;
        public Guna2GradientPanelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2GradientPanel);
        }

        public void Apply(Guna2GradientPanel control)
        {
            var theme = _themeManager.Current;

            // Background
            control.FillColor = theme.SurfaceBackground;
            control.FillColor2 = ControlPaint.Light(theme.SurfaceBackground, 0.03f);

            // Border
            control.BorderColor = Color.FromArgb(225, 228, 232);
            control.BorderThickness = 1;
            control.BorderRadius = 20; 
             
            control.UseTransparentBackground = true;

            // Shadow
            control.ShadowDecoration.Enabled = true;
            control.ShadowDecoration.Depth = 18;
            control.ShadowDecoration.BorderRadius = 20;
            control.ShadowDecoration.Color = Color.FromArgb(30, 0, 0, 0);

            control.BackColor = Color.Transparent;
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2GradientPanel)control);
        }
    }
}



