using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2CheckBoxThemeHandler : IControlThemeHandler<Guna2CheckBox>
    {
        private readonly IThemeManager _themeManager;
        public Guna2CheckBoxThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2CheckBox);
        }

        public void Apply(Guna2CheckBox control)
        {
            var theme = _themeManager.Current;
            control.UncheckedState.BorderThickness = 2;

            control.UncheckedState.FillColor = Color.White;
            control.UncheckedState.BorderColor = Color.FromArgb(110, 118, 129);

            control.CheckedState.FillColor = theme.PrimaryColor;
            control.CheckedState.BorderColor = theme.PrimaryColor;

            control.CheckMarkColor = Color.White;

        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2CheckBox)control);
        }
    }
}



