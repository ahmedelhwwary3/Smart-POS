using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2ImageCheckBoxThemeHandler : IControlThemeHandler<Guna2ImageCheckBox>
    {
        private readonly IThemeManager _themeManager;
        public Guna2ImageCheckBoxThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }

        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2ImageCheckBox);
        }

        public void Apply(Guna2ImageCheckBox control)
        {
            var theme = _themeManager.Current;

        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2ImageCheckBox)control);
        }
    }
}



