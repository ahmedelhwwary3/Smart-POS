using SmartPOS_UILayer.Preferences.Preference.Theme;
using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers
{
    public class FormThemeHandler : IControlThemeHandler<Form>
    {
        private readonly IThemeManager _themeManager;
        public FormThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Form);
        }

        public void Apply(Form form)
        {
            var theme = _themeManager.CurrentTheme;

            form.BackColor = theme.WindowBackground;
            form.ForeColor = theme.PrimaryText; 
        }

        public void Apply(Control control)
        {
            Apply((Form)control);
        }
    }
}

