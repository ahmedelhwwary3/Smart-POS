using SmartPOS_UILayer.Controls;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class Guna2PrimaryButtonThemeHandler : IControlThemeHandler<ctrlSmartPrimaryButton>
    {
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(ctrlSmartPrimaryButton);
        }

        public void Apply(ctrlSmartPrimaryButton control)
        {
            var theme = ThemeManager.Current;

            // Normal
            control.FillColor = theme.PrimaryColor;
            control.ForeColor = Color.White;

            control.BorderColor = theme.PrimaryColor;
            control.BorderThickness = 0;
            control.BorderRadius = theme.BorderRadius;

            control.Cursor = Cursors.Hand;
            control.Animated = theme.Animated;

            // Hover
            control.HoverState.FillColor = theme.PrimaryHoverColor;
            control.HoverState.ForeColor = Color.White;
            control.HoverState.BorderColor = theme.PrimaryHoverColor;

            // Checked
            control.CheckedState.FillColor = theme.PrimaryPressedColor;
            control.CheckedState.ForeColor = Color.White;
            control.CheckedState.BorderColor = theme.PrimaryPressedColor;

            // Disabled
            control.DisabledState.FillColor = theme.DisabledColor;
            control.DisabledState.ForeColor = theme.DisabledText;
            control.DisabledState.BorderColor = theme.DisabledColor;

            // Focus
            control.FocusedColor = Color.Transparent;
        }

        public void Apply(Control control)
        {
            Apply((ctrlSmartPrimaryButton)control);
        }
    }
}
