using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class CheckBoxThemeHandler : IControlThemeHandler<CheckBox>
    {
        public bool CanHandle(Control control)
        {
            return control is CheckBox;
        }

        public void Apply(CheckBox checkBox)
        {
            var theme = ThemeManager.Current;

            checkBox.BackColor = Color.Transparent;
            checkBox.ForeColor = theme.PrimaryText;
             
        }

        public void Apply(Control control)
        {
            Apply((CheckBox)control);
        }
    }
}
