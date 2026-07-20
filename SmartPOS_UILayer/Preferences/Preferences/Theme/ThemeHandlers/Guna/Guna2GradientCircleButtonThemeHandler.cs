using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2GradientCircleButtonThemeHandler : IControlThemeHandler<Guna2GradientCircleButton>
    {
        private readonly IThemeManager _themeManager;
        public Guna2GradientCircleButtonThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2GradientCircleButton);
        }

        public void Apply(Guna2GradientCircleButton control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.PrimaryColor;
            control.FillColor2 = theme.SecondaryColor;

            control.ForeColor = theme.PrimaryText;

            control.BorderColor = theme.BorderColor;
            control.BorderThickness = theme.BorderThickness;
             
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2GradientCircleButton)control);
        }
    }
}



