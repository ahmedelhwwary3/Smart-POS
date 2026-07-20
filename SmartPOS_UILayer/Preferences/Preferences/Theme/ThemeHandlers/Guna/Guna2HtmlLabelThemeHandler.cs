using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2HtmlLabelThemeHandler : IControlThemeHandler<Guna2HtmlLabel>
    {
        private readonly IThemeManager _themeManager;
        public Guna2HtmlLabelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }

        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2HtmlLabel);
        }

        public void Apply(Guna2HtmlLabel control)
        {
            var theme = _themeManager.Current;

            control.ForeColor = theme.PrimaryText;
            control.BackColor = Color.Transparent;
             

            control.Refresh();
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2HtmlLabel)control);
        }
    }
}



