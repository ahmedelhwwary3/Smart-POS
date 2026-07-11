using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2TrackBarThemeHandler : IControlThemeHandler<Guna2TrackBar>
    {
        private readonly IThemeManager _themeManager;
        public Guna2TrackBarThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2TrackBar);
        }

        public void Apply(Guna2TrackBar control)
        {
            var theme = _themeManager.CurrentTheme;

            control.FillColor = theme.DisabledColor;
            control.ThumbColor = theme.PrimaryColor;
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2TrackBar)control);
        }
    }
}

