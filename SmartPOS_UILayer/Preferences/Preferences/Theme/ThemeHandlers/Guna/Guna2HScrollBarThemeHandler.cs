using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2HScrollBarThemeHandler : IControlThemeHandler<Guna2HScrollBar>
    {
        private readonly IThemeManager _themeManager;
        public Guna2HScrollBarThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2HScrollBar);
        }

        public void Apply(Guna2HScrollBar control)
        {
            var theme = _themeManager.Current;

        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2HScrollBar)control);
        }
    }
}



