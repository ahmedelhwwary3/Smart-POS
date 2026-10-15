using Guna.UI2.WinForms;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2ContextMenueStripThemeHandler: IControlThemeHandler<Guna2ContextMenuStrip>
    {
        private readonly IThemeManager _themeManager;
        public Guna2ContextMenueStripThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2ContextMenuStrip);
        }

        public void Apply(Guna2ContextMenuStrip control)
        {
            var theme = _themeManager.Current;

            // Background
            control.BackColor = theme.SurfaceBackground;
            control.ForeColor = theme.PrimaryText; 
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2ContextMenuStrip)control);
        }
    }
}



