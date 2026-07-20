using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2CircleButtonThemeHandler : IControlThemeHandler<Guna2CircleButton>
    {
        private readonly IThemeManager _themeManager;
        public Guna2CircleButtonThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2CircleButton);
        }

        public void Apply(Guna2CircleButton control)
        {
            var theme = _themeManager.Current;

            control.Size = new Size(48, 48);

            control.FillColor = theme.PrimaryColor;
            control.FocusedColor= Color.Transparent;
            control.ForeColor = theme.PrimaryText;

            control.BorderThickness = 0;

            control.Cursor = Cursors.Hand;

            control.Animated = true;
            control.UseTransparentBackground = true; 

            control.HoverState.FillColor = theme.PrimaryHoverColor;
            control.HoverState.ForeColor = Color.White;

            control.PressedColor = ControlPaint.Dark(theme.PrimaryColor);

            control.ImageSize = new Size(18, 18);
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2CircleButton)control);
        }
    }
}



