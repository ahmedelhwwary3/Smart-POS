using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2ImageRadioButtonThemeHandler : IControlThemeHandler<Guna2ImageRadioButton>
    {
        private readonly IThemeManager _themeManager;
        public Guna2ImageRadioButtonThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2ImageRadioButton);
        }

        public void Apply(Guna2ImageRadioButton control)
        {
            var theme = _themeManager.Current;

        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2ImageRadioButton)control);
        }
    }
}



