using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class ButtonThemeHandler : IControlThemeHandler<Button>
    {
        public bool CanHandle(Control control)
        {
            return control is Button;
        }

        public void Apply(Button button)
        {
            var theme = ThemeManager.Current;

            button.BackColor = theme.PrimaryColor;
            button.ForeColor = theme.PrimaryText;
             

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = theme.BorderColor;
            button.FlatAppearance.BorderSize = theme.BorderThickness;
        }

        public void Apply(Control control)
        {
            Apply((Button)control);
        }
    }
}
