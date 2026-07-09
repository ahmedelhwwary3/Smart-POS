using SmartPOS_UILayer.Controls;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class Guna2SidebarButtonThemeHandler : IControlThemeHandler<ctrlSmartSidebarButton>
    {
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(ctrlSmartSidebarButton);
        }

        public void Apply(ctrlSmartSidebarButton control)
        {
            var theme = ThemeManager.Current;

            // Normal
            control.FillColor = Color.Transparent;
            control.ForeColor = theme.SidebarText;

            control.BorderThickness = 0;
            control.BorderRadius = 6;

            control.Cursor = Cursors.Hand;
            control.Animated = theme.Animated;

            // Hover
            control.HoverState.FillColor = theme.SidebarHover;
            control.HoverState.ForeColor = theme.SidebarHoverText;
            control.HoverState.BorderColor = Color.Transparent;

            // Checked
            control.CheckedState.FillColor = theme.SidebarSelected;
            control.CheckedState.ForeColor = theme.SidebarSelectedText;
            control.CheckedState.BorderColor = Color.Transparent;

            // Disabled
            control.DisabledState.FillColor = Color.Transparent;
            control.DisabledState.ForeColor = theme.DisabledText;
            control.DisabledState.BorderColor = Color.Transparent;

            // Focus
            control.FocusedColor = Color.Transparent;
        }

        public void Apply(Control control)
        {
            Apply((ctrlSmartSidebarButton)control);
        }
    }
}
