using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class LabelThemeHandler : IControlThemeHandler<Label>
    {
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Label);
        }

        public void Apply(Label label)
        {
            var theme = ThemeManager.Current;

            label.ForeColor = theme.PrimaryText;
            label.BackColor = Color.Transparent;
             
        }

        public void Apply(Control control)
        {
            Apply((Label)control);
        }
    }
}

