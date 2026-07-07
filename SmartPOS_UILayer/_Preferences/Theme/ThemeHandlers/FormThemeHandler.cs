using SmartPOS_UILayer.Preferences.Theme.ThemeHandlers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme.ThemeHandlers
{
    public class FormThemeHandler : IControlThemeHandler<Form>
    {
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Form);
        }

        public void Apply(Form form)
        {
            var theme = ThemeManager.Current;

            form.BackColor = theme.WindowBackground;
            form.ForeColor = theme.PrimaryText; 
        }

        public void Apply(Control control)
        {
            Apply((Form)control);
        }
    }
}

