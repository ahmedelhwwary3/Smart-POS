using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2ToggleSwitchThemeHandler : IControlThemeHandler<Guna2ToggleSwitch>
    {
        private readonly IThemeManager _themeManager;
        public Guna2ToggleSwitchThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2ToggleSwitch);
        }

        public void Apply(Guna2ToggleSwitch control)
        {
            var theme = _themeManager.Current;

            control.CheckedState.FillColor = theme.PrimaryColor;
            control.CheckedState.InnerColor = Color.White;

            control.UncheckedState.FillColor = theme.DisabledColor;
            control.UncheckedState.InnerColor = Color.White;
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2ToggleSwitch)control);
        }
    }
}



