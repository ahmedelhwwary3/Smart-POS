using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class TextBoxThemeHandler : IControlThemeHandler<TextBox>
    {
        public bool CanHandle(Control control)
        {
            return control is TextBox;
        }

        public void Apply(TextBox textBox)
        {
            var theme = ThemeManager.Current;

            textBox.BackColor = theme.InputBackground;
            textBox.ForeColor = theme.InputText;
            textBox.BorderStyle = BorderStyle.FixedSingle;
             
        }

        public void Apply(Control control)
        {
            Apply((TextBox)control);
        }
    }
}
