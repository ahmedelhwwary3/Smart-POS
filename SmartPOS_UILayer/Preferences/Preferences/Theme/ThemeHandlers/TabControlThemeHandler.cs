using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers
{
    public class TabControlThemeHandler : IControlThemeHandler<TabControl>
    {
        private readonly IThemeManager _themeManager;
        public TabControlThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(TabControl);
        }

        public void Apply(TabControl control)
        {
            var theme = _themeManager.Current; 
            control.SelectedTab.ForeColor = theme.PrimaryColor;

            // =========================================================
            // Tab Button Size
            // =========================================================

            control.ItemSize = new Size(140, 40); 

            // =========================================================
            // Selected Tab
            // =========================================================

            if (control.SelectedTab != null)
            {
                control.SelectedTab.BackColor = theme.SurfaceBackground;
                control.SelectedTab.ForeColor = theme.PrimaryText;
            }
        }

        public void Apply(Control control)
        {
            Apply((TabControl)control);
        }
    }
}


