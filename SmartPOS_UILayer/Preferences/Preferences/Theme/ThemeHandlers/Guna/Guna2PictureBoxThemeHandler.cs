using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2PictureBoxThemeHandler : IControlThemeHandler<Guna2PictureBox>
    {
        private readonly IThemeManager _themeManager;
        public Guna2PictureBoxThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2PictureBox);
        }

        public void Apply(Guna2PictureBox control)
        {
            var theme = _themeManager.Current;

            control.BackColor = Color.Transparent;
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2PictureBox)control);
        }
    }
}



