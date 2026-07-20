using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2NumericUpDownThemeHandler : IControlThemeHandler<Guna2NumericUpDown>
    {
        private readonly IThemeManager _themeManager;
        public Guna2NumericUpDownThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2NumericUpDown);
        }

        public void Apply(Guna2NumericUpDown control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.InputBackground;
            control.ForeColor = theme.InputText;

            control.BorderColor = theme.InputBorder;
            control.FocusedState.BorderColor = theme.InputFocusedBorder;

            control.BorderRadius = theme.BorderRadius;
            control.BorderThickness = theme.BorderThickness;
             
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2NumericUpDown)control);
        }
    }
}



