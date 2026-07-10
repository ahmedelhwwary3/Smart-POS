using Guna.UI2.WinForms;
using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Guna
{
    public class Guna2PanelThemeHandler : IControlThemeHandler<Guna2Panel>
    {
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Guna2Panel);
        }

        public void Apply(Guna2Panel control)
        {
            var theme = ThemeManager.Current;

            control.FillColor = theme.SurfaceBackground;
            control.BackColor=theme.WindowBackground;
            control.Margin = new Padding(0);
            control.BorderColor = theme.BorderColor;
            control.BorderThickness = 0;
            control.BorderRadius = 0; 
        }

        void IGenericControlThemeHandler.Apply(Control control)
        {
            Apply((Guna2Panel)control);
        }
    }
}

