using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2ImageButtonThemeHandler : IControlThemeHandler<Guna2ImageButton>
    {
        private readonly IThemeManager _themeManager;
        public Guna2ImageButtonThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }

        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2ImageButton);
        }

        public void Apply(Guna2ImageButton control)
        {
            var theme = _themeManager.Current;

            control.BackColor = theme.SurfaceBackground; 
            control.ForeColor = theme.PrimaryText; 
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2ImageButton)control);
        }
    }
}



