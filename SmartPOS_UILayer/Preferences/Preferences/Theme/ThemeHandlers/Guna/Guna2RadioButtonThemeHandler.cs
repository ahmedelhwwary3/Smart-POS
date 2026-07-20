using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2RadioButtonThemeHandler : IControlThemeHandler<Guna2RadioButton>
    {
        private readonly IThemeManager _themeManager;
        public Guna2RadioButtonThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2RadioButton);
        }

        public void Apply(Guna2RadioButton control)
        {
            var theme = _themeManager.Current;

            control.ForeColor = theme.PrimaryText;

            control.CheckedState.FillColor = theme.PrimaryColor;
            control.CheckedState.BorderColor = theme.PrimaryColor;

            control.UncheckedState.FillColor = theme.SurfaceBackground;
            control.UncheckedState.BorderColor = theme.BorderColor;
             
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2RadioButton)control);
        }
    }
}



