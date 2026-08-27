using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System.Drawing.Drawing2D;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Guna
{
    public class Guna2TextBoxThemeHandler : IControlThemeHandler<Guna2TextBox>
    {
        private readonly IThemeManager _themeManager;
        public Guna2TextBoxThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2TextBox);
        }

        public void Apply(Guna2TextBox control)
        {
            var theme = _themeManager.Current;

            control.FillColor = theme.InputBackground;
            control.ForeColor = theme.InputText;
            control.BackColor = Color.Transparent;
            control.PlaceholderForeColor = theme.PlaceholderText;

            control.BorderColor = theme.InputBorder;
            control.FocusedState.BorderColor = theme.InputFocusedBorder;
            control.DisabledState.BorderColor = theme.DisabledColor;

            control.BorderRadius = theme.BorderRadius;          
            control.BorderThickness = theme.BorderThickness;    

            control.BorderStyle = DashStyle.Solid;
             
            control.Cursor = Cursors.IBeam;

            control.TextOffset = new Point(5, 0);
            control.Margin = new Padding(3);

            control.Animated = true;

        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2TextBox)control);
        }
    }
}



