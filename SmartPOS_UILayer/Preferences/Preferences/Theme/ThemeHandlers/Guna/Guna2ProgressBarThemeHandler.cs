using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2ProgressBarThemeHandler : IControlThemeHandler<Guna2ProgressBar>
    {
        private readonly IThemeManager _themeManager;
        public Guna2ProgressBarThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2ProgressBar);
        }

        public void Apply(Guna2ProgressBar control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.SurfaceBackground;
            control.ProgressColor = theme.PrimaryColor;
            control.ProgressColor2 = theme.SecondaryColor;

            control.BorderRadius = theme.BorderRadius;
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2ProgressBar)control);
        }
    }
}



