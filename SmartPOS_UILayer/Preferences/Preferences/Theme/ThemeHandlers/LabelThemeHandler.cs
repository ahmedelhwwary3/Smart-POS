using SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers.Interfaces;
using SmartPOS_UILayer.Preferences.Preferences.Theme.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference.Theme.ThemeHandlers
{
    public class LabelThemeHandler : IControlThemeHandler<Label>
    {
        private readonly IThemeManager _themeManager;
        public LabelThemeHandler(IThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        public bool CanHandle(Control control)
        {
            return control.GetType() == typeof(Label);
        }

        public void Apply(Label label)
        {
            var theme = _themeManager.Current;

            label.ForeColor = theme.PrimaryText;
            label.BackColor = Color.Transparent;
             
        }

        public void Apply(Control control)
        {
            Apply((Label)control);
        }
    }
}



