using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2TileButtonThemeHandler : IControlThemeHandler<Guna2TileButton>
    {
        private readonly IThemeManager _themeManager;
        public Guna2TileButtonThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }

        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2TileButton);
        }

        public void Apply(Guna2TileButton control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.PrimaryColor;
            control.ForeColor = theme.PrimaryText;

            control.BorderColor = theme.BorderColor;
            control.BorderThickness = theme.BorderThickness;
            control.BorderRadius = theme.BorderRadius;
             
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2TileButton)control);
        }
    }
}



