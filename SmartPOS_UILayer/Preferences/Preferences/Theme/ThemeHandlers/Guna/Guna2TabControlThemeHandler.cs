using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2TabControlThemeHandler : IControlThemeHandler<Guna2TabControl>
    {
        private readonly IThemeManager _themeManager;
        public Guna2TabControlThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2TabControl);
        }

        public void Apply(Guna2TabControl control)
        {
            var theme = _themeManager.Current; 

            // =========================================================
            // Main Control
            // =========================================================

            control.BackColor = theme.WindowBackground;

            // =========================================================
            // Tab Button Size
            // =========================================================

            control.TabButtonSize = new Size(140, 40);
            control.ItemSize = new Size(140, 40);

            // =========================================================
            // Idle State
            // =========================================================

            control.TabButtonIdleState.BorderColor = Color.Empty;
            control.TabButtonIdleState.FillColor = theme.SurfaceBackground;
            control.TabButtonIdleState.InnerColor = theme.SurfaceBackground;
            control.TabButtonIdleState.ForeColor = theme.SecondaryText;

            // =========================================================
            // Hover State
            // =========================================================

            control.TabButtonHoverState.BorderColor = Color.Empty;
            control.TabButtonHoverState.FillColor = theme.SurfaceHover;
            control.TabButtonHoverState.InnerColor = theme.SurfaceHover;
            control.TabButtonHoverState.ForeColor = theme.PrimaryText;

            // =========================================================
            // Selected State
            // =========================================================

            control.TabButtonSelectedState.BorderColor = Color.Empty;
            control.TabButtonSelectedState.FillColor = theme.PrimaryColor;
            control.TabButtonSelectedState.InnerColor = theme.PrimaryColor;
            control.TabButtonSelectedState.ForeColor = theme.PrimaryText;

            // =========================================================
            // Selected Tab
            // =========================================================

            if (control.SelectedTab != null)
            {
                control.SelectedTab.BackColor = theme.SurfaceBackground;
                control.SelectedTab.ForeColor = theme.PrimaryText;
            }
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2TabControl)control);
        }
    }
}



