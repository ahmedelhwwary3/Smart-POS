using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2VScrollBarThemeHandler : IControlThemeHandler<Guna2VScrollBar>
    {
        private readonly IThemeManager _themeManager;
        public Guna2VScrollBarThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }

        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2VScrollBar);
        }

        public void Apply(Guna2VScrollBar control)
        {
            var theme = _themeManager.Current;

        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2VScrollBar)control);
        }
    }
}



