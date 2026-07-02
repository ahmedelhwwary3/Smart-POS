using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class RadioButtonThemeHandler : IControlThemeHandler<RadioButton>
    {
        public bool CanHandle(Control control)
        {
            return control is RadioButton;
        }

        public void Apply(RadioButton radioButton)
        {
            var theme = ThemeManager.Current;

            radioButton.BackColor = Color.Transparent;
            radioButton.ForeColor = theme.PrimaryText;
             
        }

        public void Apply(Control control)
        {
            Apply((RadioButton)control);
        }
    }
}
