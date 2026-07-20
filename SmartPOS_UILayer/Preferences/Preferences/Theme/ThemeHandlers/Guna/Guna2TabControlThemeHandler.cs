using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2TabControlThemeHandler : IControlThemeHandler<Guna2TabControl>
    {
        private readonly IThemeManager _themeManager;
        public Guna2TabControlThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2TabControl);
        }

        public void Apply(Guna2TabControl control)
        {
            var theme = _themeManager.Current;

        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2TabControl)control);
        }
    }
}



