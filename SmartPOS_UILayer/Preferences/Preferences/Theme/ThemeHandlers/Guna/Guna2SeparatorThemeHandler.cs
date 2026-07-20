using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2SeparatorThemeHandler : IControlThemeHandler<Guna2Separator>
    {
        private readonly IThemeManager _themeManager;
        public Guna2SeparatorThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }

        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2Separator);
        }

        public void Apply(Guna2Separator control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.SeparatorColor;
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2Separator)control);
        }
    }
}



