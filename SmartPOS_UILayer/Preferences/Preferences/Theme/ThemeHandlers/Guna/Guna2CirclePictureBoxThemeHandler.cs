using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2CirclePictureBoxThemeHandler : IControlThemeHandler<Guna2CirclePictureBox>
    {
        private readonly IThemeManager _themeManager;
        public Guna2CirclePictureBoxThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2CirclePictureBox);
        }

        public void Apply(Guna2CirclePictureBox control)
        {
            var theme = _themeManager.Current;

            control.BackColor = theme.SurfaceBackground; 
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2CirclePictureBox)control);
        }
    }
}



